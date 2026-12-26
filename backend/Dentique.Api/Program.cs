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

app.MapGet("/rendezdentclient", (AppDbContext appDbContext) =>
{   
return appDbContext.ClientTable.ToListAsync(); 

});

app.MapDelete("/rendezdentclient/{clientId:int}", async (AppDbContext appDbContext, int clientId) =>
{
var client = await appDbContext.ClientTable.FindAsync(clientId);

appDbContext.ClientTable.Remove(client); 
await appDbContext.SaveChangesAsync();
return client;    

});

app.MapPost("/rendezdentclient/import", async (IFormFile file, AppDbContext appDbContext) =>
{
using var reader = new StreamReader(file.OpenReadStream());
var lines = new List<string>();  
var firstLine = await reader.ReadLineAsync();
string? line;

while((line=await reader.ReadLineAsync())!= null)
{
lines.Add(line);        


}

var importedCount = 0;  
foreach (var clientLine in lines)
{
var columns = clientLine.Split(';');
var email = columns[3].Trim();
var alreadyExists = await appDbContext.ClientTable.AnyAsync(c => (c.OrganizationId==1) && (c.Email==email));
if (alreadyExists)
{
continue;            


}
var client = new Client{OrganizationId=1, Name=columns[0].Trim()+" "+columns[1].Trim(), Phone=columns[2].Trim(), Email=email};

appDbContext.ClientTable.Add(client);
importedCount+=1;
    

}
await appDbContext.SaveChangesAsync(); 
return importedCount;

});
app.Run();








