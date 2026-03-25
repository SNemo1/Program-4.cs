using System.Text;

namespace ShoppingCart;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        
        var catalog = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            { "Coffee", 45.5 },
            { "Tea", 30 },
            { "Snacks", 25.75 },
            { "Fanta", 50.2 }
        };
        
        var cart = new List<string>();
        int choice;

        do
        {
            Console.WriteLine("""
                              
                              0 - Exit
                              1 - Catalog
                              2 - Add
                              3 - Remove
                              4 - Order
                              """);

            choice = GetInt("Select an option: ");

            switch (choice)
            {
                case 0:
                    break;
                case 1:
                    ShowCatalog(catalog);
                    break;
                case 2:
                    Console.Write("Name: ");
                    AddToCart(Console.ReadLine(), catalog, cart);
                    break;
                case 3:
                    Console.Write("Name: ");
                    RemoveFromCart(Console.ReadLine(), cart);
                    break;
                case 4:
                    Console.WriteLine("\n--- Your Orders ---");
                    cart.GroupBy(x => x).ToList().ForEach(g => Console.WriteLine($"- {g.Key}: {g.Count()} pcs."));
                    Console.WriteLine($"Total cost: {CalculateTotal(catalog, cart)} UAH");
                    return;
                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        } while (choice != 0);

        Console.WriteLine("Exiting...");
    }

    private static void ShowCatalog(Dictionary<string, double> catalog)
    {
        Console.WriteLine("\n--- Catalog ---");
        foreach (var item in catalog)
        {
            Console.WriteLine($"{item.Key} - {item.Value} UAH");
        }
    }

    private static void AddToCart(string name, Dictionary<string, double> catalog, List<string> cart)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Invalid name.");
            return;
        }

        var key = catalog.Keys.FirstOrDefault(k => k.Equals(name, StringComparison.OrdinalIgnoreCase));
        
        if (key != null)
        {
            cart.Add(key);
            Console.WriteLine("Added.");
        }
        else
        {
            Console.WriteLine("Error: no such item in catalog.");
        }
    }

    private static void RemoveFromCart(string name, List<string> cart)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Invalid name.");
            return;
        }

        var itemToRemove = cart.FirstOrDefault(x => x.Equals(name, StringComparison.OrdinalIgnoreCase));
        
        if (itemToRemove != null && cart.Remove(itemToRemove))
        {
            Console.WriteLine("Removed.");
        }
        else
        {
            Console.WriteLine("Error: item not found in cart.");
        }
    }

    private static double CalculateTotal(Dictionary<string, double> catalog, List<string> cart)
    {
        return cart.Sum(item => catalog[item]);
    }

    private static int GetInt(string prompt)
    {
        int result;
        Console.Write(prompt);
        
        while (!int.TryParse(Console.ReadLine(), out result))
        {
            Console.Write($"Invalid input. {prompt}");
        }

        return result;
    }
}

