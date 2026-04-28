using Microsoft.EntityFrameworkCore;
using PizzaApp.Data.Entities;

namespace PizzaApp.Data.Context;

public class PizzaAppDbContext : DbContext
{
    public PizzaAppDbContext(DbContextOptions<PizzaAppDbContext> options) : base(options)
    {
    }

    public DbSet<Pizza> Pizzas { get; set; }
    public DbSet<Topping> Toppings { get; set; }
    public DbSet<PizzaTopping> PizzaToppings { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure many-to-many relationship for Pizza and Topping
        modelBuilder.Entity<PizzaTopping>()
            .HasKey(pt => new { pt.PizzaId, pt.ToppingId });

        modelBuilder.Entity<PizzaTopping>()
            .HasOne(pt => pt.Pizza)
            .WithMany(p => p.PizzaToppings)
            .HasForeignKey(pt => pt.PizzaId);

        modelBuilder.Entity<PizzaTopping>()
            .HasOne(pt => pt.Topping)
            .WithMany(t => t.PizzaToppings)
            .HasForeignKey(pt => pt.ToppingId);

        // Configure User-Cart one-to-one relationship
        modelBuilder.Entity<User>()
            .HasOne(u => u.Cart)
            .WithOne(c => c.User)
            .HasForeignKey<Cart>(c => c.UserId);

        // Configure decimal precision
        modelBuilder.Entity<Pizza>()
            .Property(p => p.BasePrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Topping>()
            .Property(t => t.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(o => o.TotalPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.PriceAtOrder)
            .HasPrecision(18, 2);

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Use a static datetime instead of DateTime.UtcNow to avoid EF Core migration warnings
        var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var systemUser = "System";

        // Seed Toppings
        var mozzarella = new Topping
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Mozzarella",
            Description = "Fresh mozzarella cheese",
            Price = 1.50m,
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        var tomatoSauce = new Topping
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111112"),
            Name = "Tomato Sauce",
            Description = "Classic tomato sauce",
            Price = 0.50m,
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        var basil = new Topping
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111113"),
            Name = "Basil",
            Description = "Fresh basil leaves",
            Price = 0.75m,
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        var pepperoni = new Topping
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111114"),
            Name = "Pepperoni",
            Description = "Spicy pepperoni slices",
            Price = 2.00m,
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        var ham = new Topping
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111115"),
            Name = "Ham",
            Description = "Sliced ham",
            Price = 2.00m,
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        var pineapple = new Topping
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111116"),
            Name = "Pineapple",
            Description = "Sweet pineapple chunks",
            Price = 1.50m,
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        var sausage = new Topping
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111117"),
            Name = "Sausage",
            Description = "Italian sausage",
            Price = 2.00m,
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        var bacon = new Topping
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111118"),
            Name = "Bacon",
            Description = "Crispy bacon pieces",
            Price = 2.50m,
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        var bellPeppers = new Topping
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111119"),
            Name = "Bell Peppers",
            Description = "Fresh bell peppers",
            Price = 1.00m,
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        var onions = new Topping
        {
            Id = Guid.Parse("11111111-1111-1111-1111-11111111111A"),
            Name = "Onions",
            Description = "Sliced onions",
            Price = 0.75m,
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        var mushrooms = new Topping
        {
            Id = Guid.Parse("11111111-1111-1111-1111-11111111111B"),
            Name = "Mushrooms",
            Description = "Fresh mushrooms",
            Price = 1.25m,
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        var olives = new Topping
        {
            Id = Guid.Parse("11111111-1111-1111-1111-11111111111C"),
            Name = "Olives",
            Description = "Black olives",
            Price = 1.00m,
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        modelBuilder.Entity<Topping>().HasData(
            mozzarella, tomatoSauce, basil, pepperoni, ham, pineapple,
            sausage, bacon, bellPeppers, onions, mushrooms, olives
        );

        // Seed Pizzas
        var margherita = new Pizza
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222221"),
            Name = "Margherita",
            Description = "Classic Italian pizza with fresh mozzarella, tomato sauce, and basil",
            BasePrice = 8.99m,
            ImageUrl = "https://images.unsplash.com/photo-1574071318508-1cdbab80d002?w=400&h=300&fit=crop",
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        var pepperoniPizza = new Pizza
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Name = "Pepperoni",
            Description = "America's favorite with mozzarella, tomato sauce, and pepperoni",
            BasePrice = 10.99m,
            ImageUrl = "https://images.unsplash.com/photo-1628840042765-356cda07504e?w=400&h=300&fit=crop",
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        var hawaiian = new Pizza
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222223"),
            Name = "Hawaiian",
            Description = "Tropical delight with ham and pineapple",
            BasePrice = 11.99m,
            ImageUrl = "https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?w=400&h=300&fit=crop",
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        var meatLovers = new Pizza
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222224"),
            Name = "Meat Lovers",
            Description = "Loaded with pepperoni, sausage, bacon, and ham",
            BasePrice = 13.99m,
            ImageUrl = "https://images.unsplash.com/photo-1534308983496-4fabb1a015ee?w=400&h=300&fit=crop",
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        var veggieSupreme = new Pizza
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222225"),
            Name = "Veggie Supreme",
            Description = "Garden fresh vegetables on a classic cheese pizza",
            BasePrice = 12.99m,
            ImageUrl = "https://images.unsplash.com/photo-1571997478779-2adcbbe9ab2f?w=400&h=300&fit=crop",
            CreatedAt = now,
            CreatedBy = systemUser,
            UpdatedAt = now,
            UpdatedBy = systemUser
        };

        modelBuilder.Entity<Pizza>().HasData(
            margherita, pepperoniPizza, hawaiian, meatLovers, veggieSupreme
        );

        // Seed Pizza-Topping relationships
        modelBuilder.Entity<PizzaTopping>().HasData(
            // Margherita: Mozzarella, Tomato Sauce, Basil
            new PizzaTopping { PizzaId = margherita.Id, ToppingId = mozzarella.Id },
            new PizzaTopping { PizzaId = margherita.Id, ToppingId = tomatoSauce.Id },
            new PizzaTopping { PizzaId = margherita.Id, ToppingId = basil.Id },

            // Pepperoni: Mozzarella, Tomato Sauce, Pepperoni
            new PizzaTopping { PizzaId = pepperoniPizza.Id, ToppingId = mozzarella.Id },
            new PizzaTopping { PizzaId = pepperoniPizza.Id, ToppingId = tomatoSauce.Id },
            new PizzaTopping { PizzaId = pepperoniPizza.Id, ToppingId = pepperoni.Id },

            // Hawaiian: Mozzarella, Tomato Sauce, Ham, Pineapple
            new PizzaTopping { PizzaId = hawaiian.Id, ToppingId = mozzarella.Id },
            new PizzaTopping { PizzaId = hawaiian.Id, ToppingId = tomatoSauce.Id },
            new PizzaTopping { PizzaId = hawaiian.Id, ToppingId = ham.Id },
            new PizzaTopping { PizzaId = hawaiian.Id, ToppingId = pineapple.Id },

            // Meat Lovers: Mozzarella, Tomato Sauce, Pepperoni, Sausage, Bacon, Ham
            new PizzaTopping { PizzaId = meatLovers.Id, ToppingId = mozzarella.Id },
            new PizzaTopping { PizzaId = meatLovers.Id, ToppingId = tomatoSauce.Id },
            new PizzaTopping { PizzaId = meatLovers.Id, ToppingId = pepperoni.Id },
            new PizzaTopping { PizzaId = meatLovers.Id, ToppingId = sausage.Id },
            new PizzaTopping { PizzaId = meatLovers.Id, ToppingId = bacon.Id },
            new PizzaTopping { PizzaId = meatLovers.Id, ToppingId = ham.Id },

            // Veggie Supreme: Mozzarella, Tomato Sauce, Bell Peppers, Onions, Mushrooms, Olives
            new PizzaTopping { PizzaId = veggieSupreme.Id, ToppingId = mozzarella.Id },
            new PizzaTopping { PizzaId = veggieSupreme.Id, ToppingId = tomatoSauce.Id },
            new PizzaTopping { PizzaId = veggieSupreme.Id, ToppingId = bellPeppers.Id },
            new PizzaTopping { PizzaId = veggieSupreme.Id, ToppingId = onions.Id },
            new PizzaTopping { PizzaId = veggieSupreme.Id, ToppingId = mushrooms.Id },
            new PizzaTopping { PizzaId = veggieSupreme.Id, ToppingId = olives.Id }
        );
    }
}
