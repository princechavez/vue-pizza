using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PizzaApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pizzas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    BasePrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pizzas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Toppings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Toppings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                    FirstName = table.Column<string>(type: "TEXT", nullable: false),
                    LastName = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PizzaToppings",
                columns: table => new
                {
                    PizzaId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ToppingId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PizzaToppings", x => new { x.PizzaId, x.ToppingId });
                    table.ForeignKey(
                        name: "FK_PizzaToppings_Pizzas_PizzaId",
                        column: x => x.PizzaId,
                        principalTable: "Pizzas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PizzaToppings_Toppings_ToppingId",
                        column: x => x.ToppingId,
                        principalTable: "Toppings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Carts_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CartId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PizzaId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartItems_Carts_CartId",
                        column: x => x.CartId,
                        principalTable: "Carts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Pizzas_PizzaId",
                        column: x => x.PizzaId,
                        principalTable: "Pizzas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    OrderId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PizzaId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    PriceAtOrder = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Pizzas_PizzaId",
                        column: x => x.PizzaId,
                        principalTable: "Pizzas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Pizzas",
                columns: new[] { "Id", "BasePrice", "CreatedAt", "CreatedBy", "Description", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-222222222221"), 8.99m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "Classic Italian pizza with fresh mozzarella, tomato sauce, and basil", "Margherita", new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), 10.99m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "America's favorite with mozzarella, tomato sauce, and pepperoni", "Pepperoni", new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" },
                    { new Guid("22222222-2222-2222-2222-222222222223"), 11.99m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "Tropical delight with ham and pineapple", "Hawaiian", new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" },
                    { new Guid("22222222-2222-2222-2222-222222222224"), 13.99m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "Loaded with pepperoni, sausage, bacon, and ham", "Meat Lovers", new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" },
                    { new Guid("22222222-2222-2222-2222-222222222225"), 12.99m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "Garden fresh vegetables on a classic cheese pizza", "Veggie Supreme", new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" }
                });

            migrationBuilder.InsertData(
                table: "Toppings",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Description", "Name", "Price", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "Fresh mozzarella cheese", "Mozzarella", 1.50m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" },
                    { new Guid("11111111-1111-1111-1111-111111111112"), new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "Classic tomato sauce", "Tomato Sauce", 0.50m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" },
                    { new Guid("11111111-1111-1111-1111-111111111113"), new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "Fresh basil leaves", "Basil", 0.75m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" },
                    { new Guid("11111111-1111-1111-1111-111111111114"), new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "Spicy pepperoni slices", "Pepperoni", 2.00m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" },
                    { new Guid("11111111-1111-1111-1111-111111111115"), new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "Sliced ham", "Ham", 2.00m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" },
                    { new Guid("11111111-1111-1111-1111-111111111116"), new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "Sweet pineapple chunks", "Pineapple", 1.50m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" },
                    { new Guid("11111111-1111-1111-1111-111111111117"), new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "Italian sausage", "Sausage", 2.00m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" },
                    { new Guid("11111111-1111-1111-1111-111111111118"), new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "Crispy bacon pieces", "Bacon", 2.50m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" },
                    { new Guid("11111111-1111-1111-1111-111111111119"), new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "Fresh bell peppers", "Bell Peppers", 1.00m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" },
                    { new Guid("11111111-1111-1111-1111-11111111111a"), new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "Sliced onions", "Onions", 0.75m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" },
                    { new Guid("11111111-1111-1111-1111-11111111111b"), new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "Fresh mushrooms", "Mushrooms", 1.25m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" },
                    { new Guid("11111111-1111-1111-1111-11111111111c"), new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System", "Black olives", "Olives", 1.00m, new DateTime(2026, 4, 27, 17, 36, 16, 243, DateTimeKind.Utc).AddTicks(9930), "System" }
                });

            migrationBuilder.InsertData(
                table: "PizzaToppings",
                columns: new[] { "PizzaId", "ToppingId" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-222222222221"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("22222222-2222-2222-2222-222222222221"), new Guid("11111111-1111-1111-1111-111111111112") },
                    { new Guid("22222222-2222-2222-2222-222222222221"), new Guid("11111111-1111-1111-1111-111111111113") },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("11111111-1111-1111-1111-111111111112") },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("11111111-1111-1111-1111-111111111114") },
                    { new Guid("22222222-2222-2222-2222-222222222223"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("22222222-2222-2222-2222-222222222223"), new Guid("11111111-1111-1111-1111-111111111112") },
                    { new Guid("22222222-2222-2222-2222-222222222223"), new Guid("11111111-1111-1111-1111-111111111115") },
                    { new Guid("22222222-2222-2222-2222-222222222223"), new Guid("11111111-1111-1111-1111-111111111116") },
                    { new Guid("22222222-2222-2222-2222-222222222224"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("22222222-2222-2222-2222-222222222224"), new Guid("11111111-1111-1111-1111-111111111112") },
                    { new Guid("22222222-2222-2222-2222-222222222224"), new Guid("11111111-1111-1111-1111-111111111114") },
                    { new Guid("22222222-2222-2222-2222-222222222224"), new Guid("11111111-1111-1111-1111-111111111115") },
                    { new Guid("22222222-2222-2222-2222-222222222224"), new Guid("11111111-1111-1111-1111-111111111117") },
                    { new Guid("22222222-2222-2222-2222-222222222224"), new Guid("11111111-1111-1111-1111-111111111118") },
                    { new Guid("22222222-2222-2222-2222-222222222225"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("22222222-2222-2222-2222-222222222225"), new Guid("11111111-1111-1111-1111-111111111112") },
                    { new Guid("22222222-2222-2222-2222-222222222225"), new Guid("11111111-1111-1111-1111-111111111119") },
                    { new Guid("22222222-2222-2222-2222-222222222225"), new Guid("11111111-1111-1111-1111-11111111111a") },
                    { new Guid("22222222-2222-2222-2222-222222222225"), new Guid("11111111-1111-1111-1111-11111111111b") },
                    { new Guid("22222222-2222-2222-2222-222222222225"), new Guid("11111111-1111-1111-1111-11111111111c") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_CartId",
                table: "CartItems",
                column: "CartId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_PizzaId",
                table: "CartItems",
                column: "PizzaId");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_UserId",
                table: "Carts",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_PizzaId",
                table: "OrderItems",
                column: "PizzaId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PizzaToppings_ToppingId",
                table: "PizzaToppings",
                column: "ToppingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "PizzaToppings");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Pizzas");

            migrationBuilder.DropTable(
                name: "Toppings");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
