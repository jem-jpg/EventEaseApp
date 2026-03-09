using EventEaseApp.Components;
using EventEaseApp.Models; // Make sure this is added so EventStore is visible
using EventEaseApp.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register shared event store
builder.Services.AddSingleton<EventStore>();

//Register shared registration store
builder.Services.AddSingleton<RegistrationStore>();

//Register Session Tracker


builder.Services.AddScoped<SessionTracker>();





var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
