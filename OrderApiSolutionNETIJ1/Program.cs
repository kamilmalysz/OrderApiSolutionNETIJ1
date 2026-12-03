using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.AspNetCore.Mvc;
using OrderApi.Application.Contracts;
using OrderApi.Application.DTO;
using OrderApi.Domain;
using OrderApi.Infrastructure.Repostories;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);//

// Add services to the container.

builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();//





// Configure the HTTP request pipeline.

app.UseHttpsRedirection();//

//var summaries = new[]
//{
//    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
//};

app.MapGet("/", () => "Hello OrderAPI!");
app.MapGet("/VeryHello/GetWelcome", () => "Hello OrderAPI and Walcome!");

app.MapGet("/orders", (IOrderRepository repo) => repo.GetListAsync());
app.MapGet("/NewGuid", (IOrderRepository repo) => Guid.NewGuid());
app.MapGet("/orders2", (IOrderRepository repo) => repo.GetListAsync());
app.MapGet("/orders3", (IOrderRepository repo) => repo.GetListAsync());
app.MapGet("/orders4", (IOrderRepository repo) => repo.GetListAsync());

app.MapGet("/orders/{id:guid}", (Guid id, IOrderRepository repo) =>
{
    Order? order = repo.GetById(id);

    if (order is null) return Results.NotFound();

    return Results.Ok(order);
    
});

app.MapPost("/orders", (CreateOrderRequest requst, IOrderRepository repo) =>
{
    if (requst.CustomerId == Guid.Empty)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["CustomerId"] = ["Id klienta jest wymagane"],
        });
    }
    var order =  Order.Create(Guid.NewGuid(), requst.CustomerId);
    repo.Add(order);

    return Results.Created($"/orders/{order.Id}", order);
});


app.MapDelete("/orders/{id:guid}", async (Guid id, IOrderRepository repo) =>
{
    var order = repo.GetById(id);

    if (order is null) return Results.NotFound();

   await repo.DeleteAsync(id);
    return Results.NoContent();
});


app.MapPatch("/orders/{id:guid}",  async (Guid id, [FromBody] UpdateOrderRequest requst, IOrderRepository repo) =>
{
    Order? order = await repo.GetByIdAsync(id);

    if (order is null) return Results.NotFound();

    try
    {
        order.TransitionTo(requst.Status);
    }
    catch (InvalidOperationException e)
    {

        return Results.Problem(detail: e.Message, statusCode: 409, title: "Niepoprawna zmiana stanu zamowienia", type: "link do opisania tego problemu");
    }

    //tutaj jeszcze zapis

    await repo.UpdateAsync(order);

    return Results.Ok(order);

    //return Results.NoContent() ;

});


//wysylanie danych, np dodawanie
//app.MapPost

//aktualizacjia całego rekordu
//app.MapPut

//aktualizacjia czesci rekordu
//app.MapPatch

//usuwanie
//app.MapDelete


//app.MapGet("/weatherforecast/", () =>
//{
//    var forecast = Enumerable.Range(1, 5).Select(index =>
//        new WeatherForecast
//        (
//            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//            Random.Shared.Next(-20, 55),
//            summaries[Random.Shared.Next(summaries.Length)]
//        ))
//        .ToArray();
//    return forecast;
//});

/////weatherforecast/{{weatherId}}
//app.MapGet("/weatherforecast/{weatherId:int}", (int weatherId) =>
//{
//    var tmp1 = new WeatherForecast
//        (
//            DateOnly.FromDateTime(DateTime.Now.AddDays(weatherId)),
//            Random.Shared.Next(-20, 55),
//            summaries[Random.Shared.Next(summaries.Length)]
//        );

//    return Results.Ok(tmp1);
//});

app.Run();//

//internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
//{
//    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
//}
