using NorthwindContext;

namespace UWS_InternetScripting_Week4;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--WEEK 4 EXERCISES--");
        Console.WriteLine("Please select from the following options to view the exercise outcome:");
        Console.WriteLine("1: Joining Tables");
        Console.WriteLine("2: Filtering by Country");
        Console.WriteLine("3: NAME_HERE");  //TODO: Add Exercise name here
        Console.WriteLine("4: NAME_HERE");  //TODO: Add Exercise name here
        Console.WriteLine("5: Quit");
        Console.WriteLine("Created by: Aaron Hamilton | Banner ID:B00869530");
        Console.WriteLine("");
        Console.Write("Select an option: ");
        String choice = Console.ReadLine();

        if (choice == "1")
        {
            Exercise1();
        } else if (choice == "2")
        {
            Exercise2();
        }else if (choice == "3")
        {
            Exercise3();
        }else if (choice == "4")
        {
            Exercise4();
        }else if (choice == "5")
        {
            AnyKeyQuit();
        }

        static void Exercise1()
        {
            NorthwindDatabase db = new NorthwindDatabase();
            Console.WriteLine("Create a console application that connects to the SQLite Northwind Database.");
            Console.WriteLine("Display all the 'Product IDs' and 'Product Names'.");
            Console.WriteLine("Also display the 'Supplier Name' of each 'Product'.");
            Console.WriteLine();
            
            List<ProductSupplier> productSuppliers = db.Products.Join(db.Suppliers,
            p => p.SupplierID, s => s.SupplierID,
            (p,s) => new ProductSupplier()
            {
                SupplierID = p.SupplierID,
                SupplierName = s.SupplierName,
                ContactName = s.ContactName,
                Address = s.Address,
                City = s.City,
                PostalCode = s.PostalCode,
                Country = s.Country,
                Phone = s.Phone,
                ProductID = p.ProductID,
                ProductName = p.ProductName,
                CategoryID = p.CategoryID,
                Unit = p.Unit,
                Price = p.Price            

            }).ToList();

            foreach(ProductSupplier productSupplier in productSuppliers)
            {
                Console.WriteLine($"{productSupplier.ProductName} ({productSupplier.SupplierName})");
            }
            AnyKeyQuit();
        }

        static void Exercise2()
        {
            NorthwindDatabase db = new NorthwindDatabase();
            Console.WriteLine("Create a console application that connects to the SQLite Northwind Database.");
            Console.WriteLine("Prompt the end user to enter the name of a country.");
            Console.WriteLine("Display all the 'Customer Names' in the country entered, and list those names in alphabetical order.");
            Console.WriteLine();
            //TODO: Add Exercise here
            Console.Write("Enter a country: ");
            String country = Console.ReadLine();
            Console.WriteLine();

            List<Customer> customCustomers = db.Customers.Where(c => c.Country == country).OrderBy(c => c.CustomerName).ToList();

            Console.WriteLine($"Displaying customers based in {country}:");

            foreach (Customer customer in customCustomers)
            {
                Console.WriteLine($"{customer.CustomerName}");
            }

            AnyKeyQuit();
        }

        static void Exercise3()
        {
            //TODO: Add Exercise here
            AnyKeyQuit();
        }
        
        static void Exercise4()
        {
            //TODO: Add Exercise here
            AnyKeyQuit();
        }

        static void AnyKeyQuit()
        {
            Console.WriteLine("Press any key to quit...");
            Console.ReadKey();
        }
    }
}
