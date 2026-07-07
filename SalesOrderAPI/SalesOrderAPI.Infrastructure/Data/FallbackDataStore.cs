using SalesOrderAPI.Domain.Entities;

namespace SalesOrderAPI.Infrastructure.Data;

public static class FallbackDataStore
{
    private static readonly object SyncRoot = new();
    private static readonly List<Client> Clients = CreateClients();
    private static readonly List<Item> Items = CreateItems();
    private static readonly List<Order> Orders = CreateOrders();
    private static int _nextOrderId = Orders.Count == 0 ? 1 : Orders.Max(order => order.OrderId) + 1;
    private static int _nextOrderDetailId = Orders.SelectMany(order => order.OrderDetails).Count() == 0
        ? 1
        : Orders.SelectMany(order => order.OrderDetails).Max(detail => detail.OrderDetailId) + 1;

    public static List<Client> GetClients()
    {
        lock (SyncRoot)
        {
            return Clients.Select(CloneClient).ToList();
        }
    }

    public static Client? GetClientById(int id)
    {
        lock (SyncRoot)
        {
            return Clients.FirstOrDefault(client => client.ClientId == id) is { } client ? CloneClient(client) : null;
        }
    }

    public static Client? GetClientByName(string customerName)
    {
        lock (SyncRoot)
        {
            return Clients.FirstOrDefault(client => string.Equals(client.CustomerName, customerName, StringComparison.OrdinalIgnoreCase)) is { } client
                ? CloneClient(client)
                : null;
        }
    }

    public static Client AddClient(Client client)
    {
        lock (SyncRoot)
        {
            var stored = CloneClient(client);
            stored.ClientId = Clients.Count == 0 ? 1 : Clients.Max(entry => entry.ClientId) + 1;
            Clients.Add(stored);
            return CloneClient(stored);
        }
    }

    public static List<Item> GetItems()
    {
        lock (SyncRoot)
        {
            return Items.Select(CloneItem).ToList();
        }
    }

    public static Item? GetItemById(int id)
    {
        lock (SyncRoot)
        {
            return Items.FirstOrDefault(item => item.ItemId == id) is { } item ? CloneItem(item) : null;
        }
    }

    public static Item? GetItemByCode(string itemCode)
    {
        lock (SyncRoot)
        {
            return Items.FirstOrDefault(item => string.Equals(item.ItemCode, itemCode, StringComparison.OrdinalIgnoreCase)) is { } item
                ? CloneItem(item)
                : null;
        }
    }

    public static Item? GetItemByDescription(string description)
    {
        lock (SyncRoot)
        {
            return Items.FirstOrDefault(item => string.Equals(item.Description, description, StringComparison.OrdinalIgnoreCase)) is { } item
                ? CloneItem(item)
                : null;
        }
    }

    public static Item AddItem(Item item)
    {
        lock (SyncRoot)
        {
            var stored = CloneItem(item);
            stored.ItemId = Items.Count == 0 ? 1 : Items.Max(entry => entry.ItemId) + 1;
            Items.Add(stored);
            return CloneItem(stored);
        }
    }

    public static (List<Order> Items, int TotalCount) GetOrdersPaged(string? search, string? orderNumber, string? sortBy, string? sortDirection, int pageNumber, int pageSize)
    {
        lock (SyncRoot)
        {
            var query = Orders.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(order => order.Client != null && order.Client.CustomerName.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(orderNumber) && int.TryParse(orderNumber, out var parsedOrderId))
            {
                query = query.Where(order => order.OrderId == parsedOrderId);
            }

            var descending = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
            query = (sortBy?.ToLowerInvariant(), descending) switch
            {
                ("customer", false) => query.OrderBy(order => order.Client!.CustomerName),
                ("customer", true) => query.OrderByDescending(order => order.Client!.CustomerName),
                ("date", false) => query.OrderBy(order => order.OrderDate),
                ("date", true) => query.OrderByDescending(order => order.OrderDate),
                ("subtotal", false) => query.OrderBy(order => order.SubTotal),
                ("subtotal", true) => query.OrderByDescending(order => order.SubTotal),
                ("tax", false) => query.OrderBy(order => order.TaxTotal),
                ("tax", true) => query.OrderByDescending(order => order.TaxTotal),
                ("grandtotal", false) => query.OrderBy(order => order.GrandTotal),
                ("grandtotal", true) => query.OrderByDescending(order => order.GrandTotal),
                _ => query.OrderByDescending(order => order.OrderDate)
            };

            var totalCount = query.Count();
            var items = query.Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(CloneOrder).ToList();
            return (items, totalCount);
        }
    }

    public static Order? GetOrderById(int id)
    {
        lock (SyncRoot)
        {
            return Orders.FirstOrDefault(order => order.OrderId == id) is { } order ? CloneOrder(order) : null;
        }
    }

    public static Order AddOrder(Order order)
    {
        lock (SyncRoot)
        {
            var stored = CloneOrder(order);
            stored.OrderId = _nextOrderId++;
            stored.OrderDetails = stored.OrderDetails
                .Select(detail =>
                {
                    detail.OrderId = stored.OrderId;
                    detail.OrderDetailId = _nextOrderDetailId++;
                    return detail;
                })
                .ToList();

            Orders.Add(stored);
            return CloneOrder(stored);
        }
    }

    public static Order UpdateOrder(Order order)
    {
        lock (SyncRoot)
        {
            var existingIndex = Orders.FindIndex(existing => existing.OrderId == order.OrderId);
            if (existingIndex < 0)
            {
                throw new InvalidOperationException($"Order {order.OrderId} not found.");
            }

            var stored = CloneOrder(order);
            stored.OrderDetails = stored.OrderDetails
                .Select(detail =>
                {
                    detail.OrderId = stored.OrderId;
                    detail.OrderDetailId = detail.OrderDetailId == 0 ? _nextOrderDetailId++ : detail.OrderDetailId;
                    return detail;
                })
                .ToList();

            Orders[existingIndex] = stored;
            return CloneOrder(stored);
        }
    }

    public static void DeleteOrder(int orderId)
    {
        lock (SyncRoot)
        {
            var existingIndex = Orders.FindIndex(existing => existing.OrderId == orderId);
            if (existingIndex >= 0)
            {
                Orders.RemoveAt(existingIndex);
            }
        }
    }

    private static List<Client> CreateClients()
    {
        return new List<Client>
        {
            new() { ClientId = 1, CustomerName = "Acme Retail Ltd", Address = "12 Market Street", City = "London", Phone = "+44 20 1111 1001", Email = "contact@acmeretail.co.uk" },
            new() { ClientId = 2, CustomerName = "Northwind Traders", Address = "77 Commerce Ave", City = "Manchester", Phone = "+44 20 1111 1002", Email = "info@northwind.com" },
            new() { ClientId = 3, CustomerName = "BluePeak Supplies", Address = "11 Industrial Road", City = "Birmingham", Phone = "+44 20 1111 1003", Email = "sales@bluepeak.co.uk" },
            new() { ClientId = 4, CustomerName = "Contoso Wholesale", Address = "900 Station Way", City = "Leeds", Phone = "+44 20 1111 1004", Email = "orders@contoso.com" },
            new() { ClientId = 5, CustomerName = "Evergreen Distribution", Address = "45 River Park", City = "Liverpool", Phone = "+44 20 1111 1005", Email = "hello@evergreen.co.uk" },
            new() { ClientId = 6, CustomerName = "Summit Office Solutions", Address = "88 Hill Street", City = "Bristol", Phone = "+44 20 1111 1006", Email = "support@summitoffice.co.uk" },
            new() { ClientId = 7, CustomerName = "Pioneer Hardware", Address = "22 Forge Lane", City = "Glasgow", Phone = "+44 20 1111 1007", Email = "team@pioneerhardware.co.uk" },
            new() { ClientId = 8, CustomerName = "Vertex Imports", Address = "19 Dockside", City = "Cardiff", Phone = "+44 20 1111 1008", Email = "imports@vertex.co.uk" },
            new() { ClientId = 9, CustomerName = "PrimeTech Systems", Address = "101 Innovation Park", City = "Edinburgh", Phone = "+44 20 1111 1009", Email = "sales@primetech.co.uk" },
            new() { ClientId = 10, CustomerName = "Metro Provisions", Address = "3 Central Square", City = "Sheffield", Phone = "+44 20 1111 1010", Email = "orders@metroprovisions.co.uk" }
        };
    }

    private static List<Item> CreateItems()
    {
        return new List<Item>
        {
            new() { ItemId = 1, ItemCode = "ITM-1001", Description = "Premium Office Chair", Price = 189.00m },
            new() { ItemId = 2, ItemCode = "ITM-1002", Description = "Ergonomic Desk", Price = 299.00m },
            new() { ItemId = 3, ItemCode = "ITM-1003", Description = "27 Inch Monitor", Price = 249.00m },
            new() { ItemId = 4, ItemCode = "ITM-1004", Description = "Wireless Keyboard", Price = 59.00m },
            new() { ItemId = 5, ItemCode = "ITM-1005", Description = "Wireless Mouse", Price = 39.00m },
            new() { ItemId = 6, ItemCode = "ITM-1006", Description = "USB-C Docking Station", Price = 129.00m },
            new() { ItemId = 7, ItemCode = "ITM-1007", Description = "Laser Printer", Price = 329.00m },
            new() { ItemId = 8, ItemCode = "ITM-1008", Description = "A4 Paper Pack", Price = 12.50m },
            new() { ItemId = 9, ItemCode = "ITM-1009", Description = "Shredder", Price = 149.00m },
            new() { ItemId = 10, ItemCode = "ITM-1010", Description = "Conference Phone", Price = 219.00m },
            new() { ItemId = 11, ItemCode = "ITM-1011", Description = "Network Switch", Price = 179.00m },
            new() { ItemId = 12, ItemCode = "ITM-1012", Description = "Laptop Stand", Price = 34.00m },
            new() { ItemId = 13, ItemCode = "ITM-1013", Description = "Filofax Binder", Price = 26.00m },
            new() { ItemId = 14, ItemCode = "ITM-1014", Description = "Smart HDMI Cable", Price = 18.00m },
            new() { ItemId = 15, ItemCode = "ITM-1015", Description = "Stationery Set", Price = 22.00m },
            new() { ItemId = 16, ItemCode = "ITM-1016", Description = "Presentation Remote", Price = 45.00m },
            new() { ItemId = 17, ItemCode = "ITM-1017", Description = "Label Printer", Price = 139.00m },
            new() { ItemId = 18, ItemCode = "ITM-1018", Description = "Desk Lamp", Price = 49.00m },
            new() { ItemId = 19, ItemCode = "ITM-1019", Description = "Filing Cabinet", Price = 199.00m },
            new() { ItemId = 20, ItemCode = "ITM-1020", Description = "Access Point", Price = 159.00m }
        };
    }

    private static List<Order> CreateOrders()
    {
        var clients = CreateClients();
        var items = CreateItems();

        var sampleOrders = new List<Order>
        {
            new()
            {
                OrderId = 1001,
                ClientId = 1,
                OrderDate = DateTime.UtcNow.AddDays(-2),
                SubTotal = 597.00m,
                TaxTotal = 59.70m,
                GrandTotal = 656.70m,
                Client = clients[0],
                OrderDetails = new List<OrderDetail>
                {
                    new() { OrderDetailId = 1, OrderId = 1001, ItemId = 1, Quantity = 2, Price = 189.00m, TaxRate = 10m, ExclAmount = 378.00m, TaxAmount = 37.80m, InclAmount = 415.80m, Item = items[0] },
                    new() { OrderDetailId = 2, OrderId = 1001, ItemId = 4, Quantity = 3, Price = 59.00m, TaxRate = 10m, ExclAmount = 177.00m, TaxAmount = 17.70m, InclAmount = 194.70m, Item = items[3] },
                    new() { OrderDetailId = 3, OrderId = 1001, ItemId = 5, Quantity = 1, Price = 39.00m, TaxRate = 10m, ExclAmount = 39.00m, TaxAmount = 3.90m, InclAmount = 42.90m, Item = items[4] }
                }
            },
            new()
            {
                OrderId = 1002,
                ClientId = 4,
                OrderDate = DateTime.UtcNow.AddDays(-1),
                SubTotal = 548.00m,
                TaxTotal = 54.80m,
                GrandTotal = 602.80m,
                Client = clients[3],
                OrderDetails = new List<OrderDetail>
                {
                    new() { OrderDetailId = 4, OrderId = 1002, ItemId = 2, Quantity = 1, Price = 299.00m, TaxRate = 10m, ExclAmount = 299.00m, TaxAmount = 29.90m, InclAmount = 328.90m, Item = items[1] },
                    new() { OrderDetailId = 5, OrderId = 1002, ItemId = 6, Quantity = 1, Price = 129.00m, TaxRate = 10m, ExclAmount = 129.00m, TaxAmount = 12.90m, InclAmount = 141.90m, Item = items[5] },
                    new() { OrderDetailId = 6, OrderId = 1002, ItemId = 8, Quantity = 9, Price = 12.50m, TaxRate = 10m, ExclAmount = 112.50m, TaxAmount = 11.25m, InclAmount = 123.75m, Item = items[7] }
                }
            }
        };

        return sampleOrders;
    }

    private static Client CloneClient(Client source) => new()
    {
        ClientId = source.ClientId,
        CustomerName = source.CustomerName,
        Address = source.Address,
        City = source.City,
        Phone = source.Phone,
        Email = source.Email
    };

    private static Item CloneItem(Item source) => new()
    {
        ItemId = source.ItemId,
        ItemCode = source.ItemCode,
        Description = source.Description,
        Price = source.Price
    };

    private static Order CloneOrder(Order source) => new()
    {
        OrderId = source.OrderId,
        ClientId = source.ClientId,
        OrderDate = source.OrderDate,
        SubTotal = source.SubTotal,
        TaxTotal = source.TaxTotal,
        GrandTotal = source.GrandTotal,
        Client = source.Client is null ? null : CloneClient(source.Client),
        OrderDetails = source.OrderDetails.Select(CloneOrderDetail).ToList()
    };

    private static OrderDetail CloneOrderDetail(OrderDetail source) => new()
    {
        OrderDetailId = source.OrderDetailId,
        OrderId = source.OrderId,
        ItemId = source.ItemId,
        Quantity = source.Quantity,
        Price = source.Price,
        TaxRate = source.TaxRate,
        ExclAmount = source.ExclAmount,
        TaxAmount = source.TaxAmount,
        InclAmount = source.InclAmount,
        Note = source.Note,
        Item = source.Item is null ? null : CloneItem(source.Item)
    };
}
