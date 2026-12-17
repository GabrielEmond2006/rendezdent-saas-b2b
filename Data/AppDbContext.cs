using System.Data.Common;
using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore;

namespace RendezDent.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
     : base(options)
    {
    }   
    public DbSet<Client> ClientTable;
    public DbSet<Interaction> InteractionTable; 
    public DbSet<Organization> OrganizationTable;
    public DbSet<User> UserTable;


}