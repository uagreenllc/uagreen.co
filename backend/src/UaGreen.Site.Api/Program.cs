using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using UaGreen.Site.Api.Common;
using UaGreen.Site.Api.Features.Admin;
using UaGreen.Site.Api.Features.Orders;
using UaGreen.Site.Api.Infrastructure.Auth;
using UaGreen.Site.Api.Infrastructure.Crm;
using UaGreen.Site.Api.Infrastructure.Captcha;
using UaGreen.Site.Api.Infrastructure.Chat;
using UaGreen.Site.Api.Infrastructure.Email;
using UaGreen.Site.Api.Infrastructure.Geo;
using UaGreen.Site.Api.Infrastructure.Import;
using UaGreen.Site.Api.Infrastructure.Payments;
using UaGreen.Site.Api.Infrastructure.Persistence;
using UaGreen.Site.Api.Infrastructure.RateLimiting;
using UaGreen.Site.Api.Infrastructure.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")).UseSnakeCaseNamingConvention());

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.Configure<AppOptions>(builder.Configuration.GetSection("App"));
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Smtp"));
builder.Services.Configure<NotificationOptions>(builder.Configuration.GetSection("Notifications"));
builder.Services.Configure<MonobankOptions>(builder.Configuration.GetSection("Monobank"));
builder.Services.Configure<MonoPartsOptions>(builder.Configuration.GetSection("MonoParts"));
builder.Services.Configure<FileStorageOptions>(builder.Configuration.GetSection("Storage"));
builder.Services.AddOptions<GospodarOptions>()
    .Bind(builder.Configuration.GetSection("Gospodar"))
    .Validate(o => !string.IsNullOrWhiteSpace(o.BaseUrl), "Gospodar:BaseUrl is required.")
    .ValidateOnStart();

builder.Services.AddHttpClient<GospodarClient>((sp, http) =>
{
    var opts = sp.GetRequiredService<IOptions<GospodarOptions>>().Value;
    http.BaseAddress = new Uri(opts.BaseUrl);
    http.Timeout = TimeSpan.FromSeconds(Math.Max(60, opts.TimeoutSeconds * 2));
}).AddStandardResilienceHandler();
builder.Services.AddHttpClient(nameof(CrmSync), http => http.Timeout = TimeSpan.FromSeconds(20));
builder.Services.AddScoped<CrmSync>();
builder.Services.AddHostedService<CrmSyncWorker>();
builder.Services.AddHostedService<PaymentRequisitesSync>();
builder.Services.Configure<SiteChatOptions>(builder.Configuration.GetSection("SiteChat"));
builder.Services.AddHttpClient<GospodarChatClient>((sp, http) =>
{
    var opts = sp.GetRequiredService<IOptions<GospodarOptions>>().Value;
    http.BaseAddress = new Uri(opts.BaseUrl);
    http.Timeout = opts.IntegrationTimeout; // a visitor waits on every chat call: 5 s cap, retries included
}).AddStandardResilienceHandler(o => o.Retry.DisableForUnsafeHttpMethods()); // no retried POSTs: duplicate messages
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<SessionEpochCache>();
builder.Services.AddHostedService<SessionEpochRefresher>();

// JWT: Gospodar-minted tokens, same key/issuer/audience (copied from TTApp).
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((bearer, jwtOpts) =>
    {
        var jwt = jwtOpts.Value;
        bearer.MapInboundClaims = false;
        bearer.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
            NameClaimType = ClaimTypes.NameIdentifier,
            RoleClaimType = ClaimTypes.Role,
            ClockSkew = TimeSpan.FromMinutes(1),
        };
        bearer.Events = new JwtBearerEvents
        {
            OnTokenValidated = ctx =>
            {
                var iat = ctx.Principal?.FindFirst(JwtRegisteredClaimNames.Iat)?.Value;
                if (iat is not null && long.TryParse(iat, out var iatUnix))
                {
                    var cache = ctx.HttpContext.RequestServices.GetRequiredService<SessionEpochCache>();
                    if (SessionEpochPolicy.IsInvalidated(DateTimeOffset.FromUnixTimeSeconds(iatUnix).UtcDateTime, cache.ValidFromUtc))
                        ctx.Fail("Session invalidated by Gospodar deploy cutoff.");
                }
                return Task.CompletedTask;
            },
        };
    });

builder.Services.AddAuthorizationBuilder().AddSitePolicies();
builder.Services.AddScoped<IAuthorizationHandler, SiteRoleHandler>();

builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
{
    var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
    p.WithOrigins(origins).WithMethods("GET", "POST", "PUT", "PATCH", "DELETE").WithHeaders("Authorization", "Content-Type");
}));

builder.Services.AddAppRateLimiting(builder.Configuration);
builder.Services.AddOutputCache(o =>
    o.AddPolicy("public", p => p.Expire(TimeSpan.FromSeconds(60)).SetVaryByQuery("*").Tag(AdminCommon.PublicCacheTag)));

builder.Services.Configure<TurnstileOptions>(builder.Configuration.GetSection("Turnstile"));
builder.Services.AddHttpClient<Turnstile>(http => http.Timeout = TimeSpan.FromSeconds(10));

builder.Services.AddSingleton<FileStorage>();
builder.Services.AddScoped<Notifier>();
builder.Services.AddScoped<UaGreen.Site.Api.Features.Orders.PaymentSync>();
// No resilience retries: an acquiring invoice/create is not idempotent.
builder.Services.AddHttpClient<MonobankAcquiring>(http =>
{
    http.BaseAddress = new Uri(MonobankAcquiring.BaseUrl);
    http.Timeout = TimeSpan.FromSeconds(20);
});
builder.Services.AddHttpClient<MonoPartsClient>((sp, http) =>
{
    http.BaseAddress = new Uri(sp.GetRequiredService<IOptions<MonoPartsOptions>>().Value.BaseUrl);
    http.Timeout = TimeSpan.FromSeconds(20);
});
builder.Services.AddHostedService<ImportRunner>();
builder.Services.AddSingleton<GeoIp>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<GeoIp>());
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));

var app = builder.Build();

// Off the startup path: the first run decodes every phone photo (~100 MB each, one at a time).
app.Lifetime.ApplicationStarted.Register(() => Task.Run(() =>
    app.Services.GetRequiredService<FileStorage>().ShrinkExisting(app.Logger, app.Lifetime.ApplicationStopping)));

await using (var scope = app.Services.CreateAsyncScope())
{
    // Single instance, no migration job, runtime image has no `dotnet ef`: migrate on boot.
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}

// Behind the stack nginx (and the shared TLS nginx): restore the client IP / scheme
// so per-IP rate limits and payment callback URLs see the real values.
var fwd = new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto };
fwd.KnownNetworks.Clear();
fwd.KnownProxies.Clear();
fwd.KnownNetworks.Add(new Microsoft.AspNetCore.HttpOverrides.IPNetwork(System.Net.IPAddress.Parse("172.16.0.0"), 12));
fwd.KnownNetworks.Add(new Microsoft.AspNetCore.HttpOverrides.IPNetwork(System.Net.IPAddress.Parse("10.0.0.0"), 8));
fwd.KnownNetworks.Add(new Microsoft.AspNetCore.HttpOverrides.IPNetwork(System.Net.IPAddress.Parse("192.168.0.0"), 16));
app.UseForwardedHeaders(fwd);

app.UseMiddleware<ProblemMiddleware>();
app.UseCors();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();
app.UseOutputCache();

if (app.Environment.IsDevelopment())
{
    // Dev only: in prod nginx serves the media volume. Lets the Nuxt dev server show images.
    var mediaRoot = Path.GetFullPath(app.Configuration["Storage:Root"] ?? "data/media", app.Environment.ContentRootPath);
    Directory.CreateDirectory(mediaRoot);
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(mediaRoot),
        RequestPath = "/media",
    });
}

if (!app.Environment.IsDevelopment() && string.IsNullOrEmpty(app.Configuration["Turnstile:SecretKey"]))
    app.Logger.LogWarning("Turnstile:SecretKey is not set: the public forms have no captcha.");

app.MapGet("/", () => "UA GREEN site API");
app.MapGet("/health", async (AppDbContext db, CancellationToken ct) =>
    await db.Database.CanConnectAsync(ct) ? Results.Ok(new { status = "ok" }) : Results.StatusCode(503));

UaGreen.Site.Api.Features.Auth.AuthEndpoints.Map(app);
UaGreen.Site.Api.Features.Catalog.CatalogEndpoints.Map(app);
UaGreen.Site.Api.Features.Catalog.FeedEndpoints.Map(app);
UaGreen.Site.Api.Features.Blog.BlogEndpoints.Map(app);
UaGreen.Site.Api.Features.Vacancies.VacanciesEndpoints.Map(app);
UaGreen.Site.Api.Features.Content.ContentEndpoints.Map(app);
UaGreen.Site.Api.Features.Orders.OrdersEndpoints.Map(app);
UaGreen.Site.Api.Features.Orders.PaymentWebhooks.Map(app);
UaGreen.Site.Api.Features.Forms.FormsEndpoints.Map(app);
UaGreen.Site.Api.Features.Audit.AuditEndpoints.Map(app);
UaGreen.Site.Api.Features.Stats.StatsEndpoints.Map(app);
UaGreen.Site.Api.Features.Chat.ChatEndpoints.Map(app);

AdminCatalogEndpoints.Map(app);
AdminBlogEndpoints.Map(app);
AdminVacanciesEndpoints.Map(app);
AdminOrdersEndpoints.Map(app);
AdminContentEndpoints.Map(app);
AdminInboxEndpoints.Map(app);
AdminUsersEndpoints.Map(app);
AdminMediaEndpoints.Map(app);
AdminDashboardEndpoints.Map(app);
AdminStatsEndpoints.Map(app);

app.Run();

public partial class Program;
