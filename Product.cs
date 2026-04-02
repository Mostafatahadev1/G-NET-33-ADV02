using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Advanced_Ass_02_Delegate
{
    public class Product
    {
        public string Name;
        public string Category;
        public decimal Price;

        public int Stock;

        public Product(string name, string category, decimal price, int stock)
        {
            Name = name;
            Category = category;
            Price = price;
            Stock = stock;
        }
    }
}
