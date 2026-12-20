using RendezDent.Api.Data;
using Microsoft.EntityFrameworkCore;
using RendezDent.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(Options => Options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/rendezdentclient", (Client client, AppDbContext appDbContext) =>
{
appDbContext.ClientTable.Add(client);
appDbContext.SaveChanges();
return client; 

});

app.Run();








