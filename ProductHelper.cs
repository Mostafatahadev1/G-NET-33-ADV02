using C__Advanced_Ass_02_Delegate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Advavced_Ass_02_Delegate
{
    public static class ProductHelper
    {
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();

            foreach (var p in products)
            {
                if (filter(p))
                    result.Add(p);
            }

            return result;
        }

        public static void PrintReport(List<Product> products, Action<Product> printer)
        {
            foreach (var p in products)
            {
                printer(p);
            }
        }

        public static List<string> TransformProducts(List<Product> products, Func<Product, string> transformer)
        {
            List<string> result = new List<string>();

            foreach (var p in products)
            {
                result.Add(transformer(p));
            }

            return result;
        }

        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new List<Product>();

            foreach (var p in products)
            {
                if (condition(p))
                    result.Add(p);
            }

            return result;
        }
    }
}
