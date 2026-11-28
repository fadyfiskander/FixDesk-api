using FixDesk.Application;
using FixDesk.Infrastructure;
using FixDesk.Infrastructure.Persistence;
using Host.Common;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi();

builder.Services.AddApplicationService();
builder.Services.AddInfrastructure(builder.Configuration);

// One place translates every domain/application error into the right HTTP status:
// not found -> 404, business rule -> 409, invalid input -> 400, rest -> 500.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ProblemDetailsExceptionHandler>();

var app = builder.Build();

app.UseCors(s =>
{
    s.AllowAnyOrigin();
    s.AllowAnyMethod();
    s.AllowAnyHeader();
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
// Must run before UseAuthorization so HttpContext.User (and ICurrentUserContext) is populated.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Local-first offline shop: the schema is ready before the first request.
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider
        .GetRequiredService<AppDbContext>()
        .Database.MigrateAsync();
}

#region Photino.NET single-instance lock and window
//app.MapFallbackToFile("index.html");

//// Start Kestrel and wait until it is actually listening.
//app.StartAsync().GetAwaiter().GetResult();
//var url = app.Services.GetRequiredService<IServer>()
//    .Features.Get<IServerAddressesFeature>()!.Addresses.First();

//try
//{
//    new PhotinoWindow()
//        .SetTitle("FixDesk")
//        .SetSize(1280, 800)
//        .Center()
//        .Load(url)
//        .WaitForClose(); // blocks until the window is closed
//}
//finally
//{
//    // Window closed => stop the service, no background process left.
//    app.StopAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult();
//}
#endregion

app.Run();
