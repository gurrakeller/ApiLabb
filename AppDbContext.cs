using ApiLabb.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiLabb;

public class AppDbContext :  DbContext
{
    public AppDbContext()//Felsöööööök
    {
    }
    
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Person> Persons { get; set; }
    public DbSet<Interest> Interests { get; set; }
    public DbSet<Link> Links { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Link>()
            .HasOne(l => l.Person)
            .WithMany(p => p.Links)
            .HasForeignKey(l => l.PersonId);

        modelBuilder.Entity<Link>()
            .HasOne(l => l.Interest)
            .WithMany(i => i.Links)
            .HasForeignKey(l => l.InterestId);
        
        // --- SEED DATA BÖRJAR HÄR ---
        modelBuilder.Entity<Person>().HasData(
            new Person { PersonId = 1, FirstName = "Gustav", LastName = "Svensson", PhoneNumber = 0701112233 },
            new Person { PersonId = 2, FirstName = "Anna", LastName = "Andersson", PhoneNumber = 0734445566 },
            new Person { PersonId = 3, FirstName = "Erik", LastName = "Eriksson", PhoneNumber = 0767778899 }
        );

        modelBuilder.Entity<Interest>().HasData(
            new Interest { InterestId = 1, InterestName = "Programmering", InterestDescription = "Att bygga grymma Web-APIer i C#" },
            new Interest { InterestId = 2, InterestName = "Fiske", InterestDescription = "Avkoppling vid sjön med kastspö" },
            new Interest { InterestId = 3, InterestName = "Gaming", InterestDescription = "Spela simulatorer och RPGs" }
        );

        modelBuilder.Entity<Link>().HasData(
            new Link { LinkId = 1, URL = "https://github.com", PersonId = 1, InterestId = 1 },
            new Link { LinkId = 2, URL = "https://fiskejournalen.se", PersonId = 2, InterestId = 2 }
        );
        // --- SEED DATA SLUTAR HÄR ---
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured) //mer felsök :angry:
        {
            optionsBuilder.UseSqlServer("Server=localhost,1433;Database=PersonDb;User Id=sa;Password=Ny77l053n.;TrustServerCertificate=True");
        }
    }
}