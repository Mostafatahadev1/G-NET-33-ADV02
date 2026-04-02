using C__Advavced_Ass_02_Delegate;

namespace C__Advanced_Ass_02_Delegate
{
    internal class Program
    {
        private static bool p;

        static void Main(string[] args)
        {
            #region List Product 
            List<Product> products = new List<Product>
              {
                  new Product("Laptop", "Electronics", 1200, 10),
                  new Product("Phone", "Electronics", 800, 25),
                  new Product("Headphones", "Electronics", 150, 40),
                  new Product("T-Shirt", "Clothing", 30, 100),
                  new Product("Jeans", "Clothing", 60, 50),
                  new Product("Chocolate", "Food", 5, 200),
                  new Product("Coffee Beans", "Food", 15, 80),
                  new Product("Novel", "Books", 20, 60)
              };

            #endregion

            #region Task one
            Console.WriteLine("--- Electronics ---");
            var electronics = ProductHelper.SearchProducts(products, p => p.Category == "Electronics");

            foreach (var p in electronics)
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");


            Console.WriteLine("\n--- Under $50 ---");
            var cheap = ProductHelper.SearchProducts(products, p => p.Price < 50);

            foreach (var p in cheap)
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            #endregion

            #region Task Two Report

            Console.WriteLine("\n--- Short Report ---");

            ProductHelper.PrintReport(products, p =>
            {
                Console.WriteLine($"{p.Name} - ${p.Price}");
            });


            Console.WriteLine("\n--- Detailed Report ---");

            ProductHelper.PrintReport(products, p =>
            {
                Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}");
            });


            #endregion

            #region Task Three Transform
            Console.WriteLine("\n--- Summary List ---");

            var summary = ProductHelper.TransformProducts(products,
                p => $"{p.Name} (${p.Price})");

            foreach (var s in summary)
                Console.WriteLine(s);


            Console.WriteLine("\n--- Price Labels ---");

            var labels = ProductHelper.TransformProducts(
            products,
            p => p.Price > 100
                ? $"{p.Name}: Expensive!"
                : $"{p.Name}: Affordable"
        );

            foreach (var label in labels)
            {
                Console.WriteLine(label);
            }
        }
            #endregion


 


     }
    
}
