using OrderManagement.Api.Middleware;
using OrderManagement.Application;
using OrderManagement.Domain.Services;
using OrderManagement.Infrastructure;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();


builder.Services.AddApplication();
builder.Services.AddInfrastructure();

builder.Services.AddSingleton<IOrderClassificationRule, HighOrderClassificationRule>();
builder.Services.AddSingleton<IOrderClassificationRule, MediumOrderClassificationRule>();
builder.Services.AddSingleton<IOrderClassificationRule, LowOrderClassificationRule>();

builder.Services.AddSingleton<OrderClassifier>(sp =>
{
    var rules = sp.GetServices<IOrderClassificationRule>();
    return new OrderClassifier(rules);
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();


app.UseHttpsRedirection();
app.MapControllers();

app.Run();