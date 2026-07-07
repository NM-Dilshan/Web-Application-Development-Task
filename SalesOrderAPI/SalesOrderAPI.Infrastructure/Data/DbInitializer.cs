using Microsoft.EntityFrameworkCore;
using SalesOrderAPI.Domain.Entities;

namespace SalesOrderAPI.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(SalesOrderDbContext context, CancellationToken cancellationToken = default)
    {
        await context.Database.MigrateAsync(cancellationToken);

        if (!await context.Clients.AnyAsync(cancellationToken))
        {
            context.Clients.AddRange(GetClients());
        }

        if (!await context.Items.AnyAsync(cancellationToken))
        {
            context.Items.AddRange(GetItems());
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    private static IEnumerable<Client> GetClients()
    {
        return new List<Client>
        {
            new() { CustomerName = "Acme Retail Ltd", Address = "12 Market Street", City = "London", Phone = "+44 20 1111 1001", Email = "contact@acmeretail.co.uk" },
            new() { CustomerName = "Northwind Traders", Address = "77 Commerce Ave", City = "Manchester", Phone = "+44 20 1111 1002", Email = "info@northwind.com" },
            new() { CustomerName = "BluePeak Supplies", Address = "11 Industrial Road", City = "Birmingham", Phone = "+44 20 1111 1003", Email = "sales@bluepeak.co.uk" },
            new() { CustomerName = "Contoso Wholesale", Address = "900 Station Way", City = "Leeds", Phone = "+44 20 1111 1004", Email = "orders@contoso.com" },
            new() { CustomerName = "Evergreen Distribution", Address = "45 River Park", City = "Liverpool", Phone = "+44 20 1111 1005", Email = "hello@evergreen.co.uk" },
            new() { CustomerName = "Summit Office Solutions", Address = "88 Hill Street", City = "Bristol", Phone = "+44 20 1111 1006", Email = "support@summitoffice.co.uk" },
            new() { CustomerName = "Pioneer Hardware", Address = "22 Forge Lane", City = "Glasgow", Phone = "+44 20 1111 1007", Email = "team@pioneerhardware.co.uk" },
            new() { CustomerName = "Vertex Imports", Address = "19 Dockside", City = "Cardiff", Phone = "+44 20 1111 1008", Email = "imports@vertex.co.uk" },
            new() { CustomerName = "PrimeTech Systems", Address = "101 Innovation Park", City = "Edinburgh", Phone = "+44 20 1111 1009", Email = "sales@primetech.co.uk" },
            new() { CustomerName = "Metro Provisions", Address = "3 Central Square", City = "Sheffield", Phone = "+44 20 1111 1010", Email = "orders@metroprovisions.co.uk" }
        };
    }

    private static IEnumerable<Item> GetItems()
    {
        return new List<Item>
        {
            new() { ItemCode = "ITM-1001", Description = "Premium Office Chair", Price = 189.00m },
            new() { ItemCode = "ITM-1002", Description = "Ergonomic Desk", Price = 299.00m },
            new() { ItemCode = "ITM-1003", Description = "27 Inch Monitor", Price = 249.00m },
            new() { ItemCode = "ITM-1004", Description = "Wireless Keyboard", Price = 59.00m },
            new() { ItemCode = "ITM-1005", Description = "Wireless Mouse", Price = 39.00m },
            new() { ItemCode = "ITM-1006", Description = "USB-C Docking Station", Price = 129.00m },
            new() { ItemCode = "ITM-1007", Description = "Laser Printer", Price = 329.00m },
            new() { ItemCode = "ITM-1008", Description = "A4 Paper Pack", Price = 12.50m },
            new() { ItemCode = "ITM-1009", Description = "Shredder", Price = 149.00m },
            new() { ItemCode = "ITM-1010", Description = "Conference Phone", Price = 219.00m },
            new() { ItemCode = "ITM-1011", Description = "Network Switch", Price = 179.00m },
            new() { ItemCode = "ITM-1012", Description = "Laptop Stand", Price = 34.00m },
            new() { ItemCode = "ITM-1013", Description = "Filofax Binder", Price = 26.00m },
            new() { ItemCode = "ITM-1014", Description = "Smart HDMI Cable", Price = 18.00m },
            new() { ItemCode = "ITM-1015", Description = "Stationery Set", Price = 22.00m },
            new() { ItemCode = "ITM-1016", Description = "Presentation Remote", Price = 45.00m },
            new() { ItemCode = "ITM-1017", Description = "Label Printer", Price = 139.00m },
            new() { ItemCode = "ITM-1018", Description = "Desk Lamp", Price = 49.00m },
            new() { ItemCode = "ITM-1019", Description = "Filing Cabinet", Price = 199.00m },
            new() { ItemCode = "ITM-1020", Description = "Access Point", Price = 159.00m }
        };
    }
}
