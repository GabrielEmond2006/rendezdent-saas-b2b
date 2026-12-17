using Microsoft.EntityFrameworkCore;

namespace RendezDent.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
     : base(options)
    {
    }   
    public DbSet<Client> ClientTable { get; set; }
    public DbSet<Interaction> InteractionTable { get; set; } 
    public DbSet<Organization> OrganizationTable { get; set; }
    public DbSet<User> UserTable { get; set; }


}