using RendezDent.Api.Data;
using Microsoft.EntityFrameworkCore;
using RendezDent.Models;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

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

                            //clients endpoints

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

if (client == null)
{
return Results.NotFound();         

}

appDbContext.ClientTable.Remove(client); 
await appDbContext.SaveChangesAsync();
return Results.Ok(client);    

});

app.MapPost("/rendezdentclient/import", async (IFormFile file, AppDbContext appDbContext) =>
{
using var reader = new StreamReader(file.OpenReadStream());
var lines = new List<string>();  
var firstLine = await reader.ReadLineAsync();
char separator = (firstLine??"").Contains('\t')?'\t':',';
if (separator==',')
{
if ((firstLine??"").Contains(';'))
{
separator = ';';            

}

}
var headers = (firstLine??"").Split(separator);
var emailIndex = Array.FindIndex(headers, h => h.Trim().ToLower().Contains("email") || h.Trim().ToLower().Contains("courriel"));
var phoneIndex = Array.FindIndex(headers, h => h.Trim().ToLower().Contains("phone") || h.Trim().ToLower().Contains("téléphone") || h.Trim().ToLower().Contains("telephone") || h.Trim().ToLower().Contains("cellulaire") || h.Trim().ToLower().Contains("mobile") || h.Trim().ToLower().Equals("cell"));
var firstNameIndex = Array.FindIndex(headers, h => h.Trim().ToLower().Contains("first") || h.Trim().ToLower().Contains("prenom") || h.Trim().ToLower().Contains("prénom"));
var lastNameIndex = Array.FindIndex(headers, h => h.Trim().ToLower().Equals("nom") || h.Trim().ToLower().Equals("name") || h.Trim().ToLower().Contains("last") || h.Trim().ToLower().Contains("famille"));
string? line;
if ((emailIndex==-1 && phoneIndex==-1) || firstNameIndex==-1 || lastNameIndex==-1)
{
return 0;         

}
while((line=await reader.ReadLineAsync())!= null)
{
lines.Add(line);        


}

var importedCount = 0;  
foreach (var clientLine in lines)
{
var columns = clientLine.Split(separator);
if (columns.Length < headers.Length)
{
continue;             


}
var email = ""; 
if (emailIndex!=-1)
{
email = columns[emailIndex].Trim(); 

}
var phone = "";
if (phoneIndex!=-1)
{
phone = columns[phoneIndex].Trim();             

}
if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(phone))
{
continue;             


} 
var alreadyExists = await appDbContext.ClientTable.AnyAsync(c => (c.OrganizationId==1) && (c.Email==email));
if (email!="" && alreadyExists)
{
continue;            


}
var client = new Client{OrganizationId=1, Name=columns[firstNameIndex].Trim()+" "+columns[lastNameIndex].Trim(), Phone=phone, Email=email};

appDbContext.ClientTable.Add(client);
importedCount+=1;
    

}
await appDbContext.SaveChangesAsync();
return importedCount;

});

app.MapPut("/rendezdentclient/{clientId:int}", async (AppDbContext appDbContext, int clientId, Client modifiedClient) =>
{
Client? client = await appDbContext.ClientTable.FindAsync(clientId);
if (client==null)
{
 return Results.NotFound();        


}
client.Name=modifiedClient.Name; 
client.Email=modifiedClient.Email; 
client.Phone=modifiedClient.Phone; 
client.CompanyName=modifiedClient.CompanyName; 
client.Status=modifiedClient.Status; 

await appDbContext.SaveChangesAsync(); 
return Results.Ok(client);

});
                                
                                //interactions endpoints

app.MapPost("/rendezdentinteraction",  async (Interaction interaction, AppDbContext appDbContext) =>
{
bool alreadyExistsAppointmentObstacle = await appDbContext.InteractionTable.AnyAsync(i => (i.ClientId==interaction.ClientId) && (i.StartTime < interaction.EndTime) && (i.EndTime > interaction.StartTime));
if (alreadyExistsAppointmentObstacle)
{
return Results.BadRequest(); 


}

await appDbContext.SaveChangesAsync();
return Results.Ok(interaction); 

}); 

app.MapGet("/rendezdentinteraction", (AppDbContext appDbContext, DateTime periodStart, DateTime periodEnd) =>
{   
return appDbContext.InteractionTable.Where(i => (i.StartTime < periodEnd) && (i.EndTime > periodStart)).OrderBy(i => i.StartTime).ToListAsync(); 

});

app.MapDelete("/rendezdentinteraction/{interactionId:int}", async (AppDbContext appDbContext, int interactionId) =>
{
var interaction = await appDbContext.InteractionTable.FindAsync(interactionId);

if (interaction == null)
{
return Results.NotFound();         

}

appDbContext.InteractionTable.Remove(interaction); 
await appDbContext.SaveChangesAsync();

return Results.Ok(interaction);    

});

app.MapPost("/rendezdentinteraction/import", async (IFormFile file, AppDbContext appDbContext) =>
{
using var reader = new StreamReader(file.OpenReadStream());
var lines = new List<string>();  
var firstLine = await reader.ReadLineAsync();
char separator = (firstLine??"").Contains('\t')?'\t':',';
if (separator==',')
{
if ((firstLine??"").Contains(';'))
{
separator = ';';            

}

}

var headers = (firstLine??"").Split(separator);
var emailIndex = Array.FindIndex(headers, h => h.Trim().ToLower().Contains("email") || h.Trim().ToLower().Contains("courriel"));
var phoneIndex = Array.FindIndex(headers, h => h.Trim().ToLower().Contains("phone") || h.Trim().ToLower().Contains("téléphone") || h.Trim().ToLower().Contains("telephone") || h.Trim().ToLower().Contains("cellulaire") || h.Trim().ToLower().Contains("mobile") || h.Trim().ToLower().Equals("cell"));
var startIndex = Array.FindIndex(headers, h => h.Trim().ToLower().Contains("début") || h.Trim().ToLower().Contains("debut") || h.Trim().ToLower().Contains("start") || h.Trim().ToLower().Contains("begin"));
var endIndex = Array.FindIndex(headers, h => h.Trim().ToLower().Contains("fin") || h.Trim().ToLower().Contains("end"));
var typeIndex = Array.FindIndex(headers, h => h.Trim().ToLower().Contains("type") || h.Trim().ToLower().Contains("soin") || h.Trim().ToLower().Contains("traitement") || h.Trim().ToLower().Contains("service")|| h.Trim().ToLower().Contains("procedure") || h.Trim().ToLower().Contains("reason"));
var notesIndex = Array.FindIndex(headers, h => h.Trim().ToLower().Contains("notes") || h.Trim().ToLower().Contains("note") || h.Trim().ToLower().Contains("commentaire") || h.Trim().ToLower().Contains("commentaires") || h.Trim().ToLower().Contains("comment") || h.Trim().ToLower().Contains("comments") || h.Trim().ToLower().Contains("remarque") || h.Trim().ToLower().Contains("remarques") || h.Trim().ToLower().Contains("description"));
string? line;
if ((emailIndex==-1 && phoneIndex==-1) || startIndex==-1 || endIndex==-1)
{
return 0;         

}

while((line=await reader.ReadLineAsync())!= null)
{
lines.Add(line);        


}

var importedCount = 0;  
foreach (var interactionLine in lines)
{
var columns = interactionLine.Split(separator);
if (columns.Length < headers.Length)
{
continue;             


}
var email = ""; 
if (emailIndex!=-1)
{
email = columns[emailIndex].Trim(); 

}
var phone = "";
if (phoneIndex!=-1)
{
phone = columns[phoneIndex].Trim();             

}
if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(phone))
{
continue;             


} 
var notes = "";
if (notesIndex!=-1)
{
notes = columns[notesIndex].Trim();             

} 
var type = "Call";
if (typeIndex!=-1)
{
type = columns[typeIndex].Trim();            

}

Client? client = null; 
if (email!="")
{
List<Client> ClientListSameEmail = await appDbContext.ClientTable.Where(c => (c.Email==email) && (c.OrganizationId==1)).ToListAsync();            
if (ClientListSameEmail.Count==1)
{
client = ClientListSameEmail[0];                 

}
else
{
continue;                

}
}
if (client==null && phone!="")
{
List<Client> ClientListSamePhone = await appDbContext.ClientTable.Where(c => (c.Phone==phone) && (c.OrganizationId==1)).ToListAsync();            
if (ClientListSamePhone.Count==1)
{
client = ClientListSamePhone[0];                 

}
else
{
continue;                

}

}
if (client==null)
{
continue;


}
var StartResponse = DateTime.TryParse(columns[startIndex].Trim(), out var startTime);
var EndResponse = DateTime.TryParse(columns[endIndex].Trim(), out var endTime);
var startTimeUniversal = startTime.ToUniversalTime();
var endTimeUniversal = endTime.ToUniversalTime();  
if (StartResponse==false || EndResponse==false)
{
continue;             

} 
bool alreadyExistsAppointmentObstacle = await appDbContext.InteractionTable.AnyAsync(i => (i.ClientId==client.Id) && (i.StartTime < endTimeUniversal) && (i.EndTime > startTimeUniversal));
if (alreadyExistsAppointmentObstacle)
{
continue;             

}

var interaction = new Interaction{ClientId=client.Id, Type=type, Notes=notes, StartTime=startTimeUniversal, EndTime=endTimeUniversal};

appDbContext.InteractionTable.Add(interaction);
importedCount+=1;
    

}
await appDbContext.SaveChangesAsync();
return importedCount;

});

app.MapPut("/rendezdentinteraction/{interactionId:int}", async (AppDbContext appDbContext, int interactionId, Interaction modifiedInteraction) =>
{
Interaction? interaction = await appDbContext.InteractionTable.FindAsync(interactionId);
if (interaction==null)
{
 return Results.NotFound();        


}
if (modifiedInteraction.StartTime > modifiedInteraction.EndTime)
{
return Results.BadRequest(); 


}
bool alreadyExistsAppointmentObstacle =  await appDbContext.InteractionTable.AnyAsync(i => (i.ClientId==interaction.ClientId) && (i.Id!=interactionId) && (i.StartTime < modifiedInteraction.EndTime) && (i.EndTime > modifiedInteraction.StartTime));
if (alreadyExistsAppointmentObstacle)
{
return Results.BadRequest(); 


}
    
    
     



interaction.Type=modifiedInteraction.Type; 
interaction.StartTime=modifiedInteraction.StartTime; 
interaction.EndTime=modifiedInteraction.EndTime; 
interaction.Status=modifiedInteraction.Status; 
interaction.Notes=modifiedInteraction.Notes;



await appDbContext.SaveChangesAsync(); 
return Results.Ok(interaction);


});

app.Run();








