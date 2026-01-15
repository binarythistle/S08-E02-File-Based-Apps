#!/home/lesja/.dotnet/dotnet run
//#:package Microsoft.AspNetCore.App
#:sdk Microsoft.NET.Sdk.Web
#:package Colorful.Console@1.2.15
//#:package System.Text.Json

//using Microsoft.AspNetCore.Builder;
//using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5001");

var app = builder.Build();

app.MapPost("/webhook", async (HttpRequest request) => 
{
    var body = await new StreamReader(request.Body).ReadToEndAsync();
    var json = System.Text.Json.JsonDocument.Parse(body);
    var platformName = json.RootElement.GetProperty("platformName").GetString();
    Colorful.Console.WriteAscii(platformName);
    return Results.Ok();
});
app.Run();

