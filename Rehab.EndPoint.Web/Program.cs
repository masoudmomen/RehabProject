using Microsoft.EntityFrameworkCore;
using Rehab.Application.Accreditations;
using Rehab.Application.Amenities;
using Rehab.Application.Blog;
using Rehab.Application.Conditions;
using Rehab.Application.Contexts;
using Rehab.Application.Email;
using Rehab.Application.Facilities;
using Rehab.Application.Highlights;
using Rehab.Application.Insurances;
using Rehab.Application.LevelsOfCare;
using Rehab.Application.Packages;
using Rehab.Application.PaymentLinks;
using Rehab.Application.Seo;
using Rehab.Application.Stripe;
using Rehab.Application.Subscriptions;
using Rehab.Application.SubstancesWeTreat;
using Rehab.Application.Tags;
using Rehab.Application.Treatments;
using Rehab.Application.Turnstile;
using Rehab.Application.WhoWeTreat;
using Rehab.EndPoint.AdminPanel.CommonService;
using Rehab.EndPoint.Web.Components;
using Rehab.EndPoint.Web.Components.Common;
using Rehab.EndPoint.Web.Endpoints;
using Rehab.EndPoint.Web.Helpers;
using Rehab.EndPoint.Web.MappingProfile;
using Rehab.Infrastructure.Settings;
using Rehab.Infrastructure.Stripe;
using Rehab.Infrastructure.Subscriptions;
using Rehab.Infrastructure.Turnstile;
using Rehab.Persistence.Contexts;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

#region Connection String
builder.Services.AddScoped<IDatabaseContext, DatabaseContext>();
var connection = builder.Configuration["ConnectionString:sqlServer"];
builder.Services.AddDbContext<DatabaseContext>(options =>
{
    options.UseSqlServer(connection);
    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging().LogTo(Console.WriteLine);
});
#endregion

#region IOC
builder.Services.AddAutoMapper(typeof(Rehab.EndPoint.Web.MappingProfile.CommonMappingProfile)); //Mapper
builder.Services.AddAutoMapper(typeof(BlogMappingProfile)); //Mapper
builder.Services.AddAutoMapper(typeof(Rehab.Application.MappingProfile.CommonMappingProfile)); //Mapper

builder.Services.AddTransient<IFacilityService, FacilityService>();
builder.Services.AddTransient<IInsuranceService, InsuranceService>();
builder.Services.AddTransient<IAccreditationService, AccreditationService>();
builder.Services.AddTransient<IAmenityService, AmenityService>();
builder.Services.AddTransient<IHighlightService, HighlightService>();
builder.Services.AddTransient<IWwtService, WwtService>();
builder.Services.AddTransient<ILevelsOfCareService, LevelsOfCareService>();
builder.Services.AddTransient<ITreatmentService, TreatmentService>();
builder.Services.AddTransient<IConditionService, ConditionService>();
builder.Services.AddTransient<ISubstancesWeTreatService, SwtService>();
builder.Services.AddTransient<ITagService, TagService>();
builder.Services.AddHttpClient<InternalLocationService>();
builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddTransient<IPackageRequestService, PackageRequestService>();
builder.Services.AddTransient<IPaymentLinkService, PaymentLinkService>();
builder.Services.Configure<PaymentLinksOptions>(
    builder.Configuration.GetSection(PaymentLinksOptions.SectionName));
builder.Services.Configure<StripeSettings>(builder.Configuration.GetSection("Stripe"));
builder.Services.AddTransient<IStripeService, StripeService>();
builder.Services.AddTransient<ISeoService, SeoService>();
builder.Services.AddTransient<IPackagePricingService, PackagePricingService>();
builder.Services.AddTransient<ISubscriptionService,SubscriptionService>();
builder.Services.AddTransient<IBlogPostService, BlogService>();
builder.Services.AddTransient<IBlogTagService,BlogTagService>();
builder.Services.AddTransient<IBlogTopicService,BlogTopicService>();
builder.Services.AddHttpContextAccessor();

// Cloudflare Turnstile: outside Development the app refuses to start without both keys.
builder.Services.AddOptions<TurnstileSettings>()
    .Bind(builder.Configuration.GetSection(TurnstileSettings.SectionName))
    .Validate(s => builder.Environment.IsDevelopment() ||
                   (!string.IsNullOrWhiteSpace(s.SiteKey) && !string.IsNullOrWhiteSpace(s.SecretKey)),
              "Turnstile:SiteKey and Turnstile:SecretKey must be configured.")
    .ValidateOnStart();
builder.Services.AddHttpClient<ITurnstileVerifier, TurnstileVerifier>(client => client.Timeout = TurnstileVerifier.HttpTimeout);
#endregion


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    // Report Lucide icons missing from wwwroot/icons/lucide-sprite.svg and unmapped/stale icon mappings.
    LucideIcons.EnableValidation(app.Environment.WebRootFileProvider, app.Logger);
    AmenityComponent.ValidateIcons();
    AgeGroupMegaMenuComponent.ValidateIcons();
    ConditionMegaMenuComponent.ValidateIcons();
    LevelOfCareComponent.ValidateIcons();
    TreatmentsListComponent.ValidateIcons();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapStripeWebHook();
app.Run();
