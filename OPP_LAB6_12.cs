using System;

namespace SimpleStockManager
{
    class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }

        
        public double CalculateTotalValue()
        {
            return Price * Quantity;
        }

        public string GetInfo()
        {
            return $"Name: {Name}, ราคา: {Price:F2} บาท, จำนวน: {Quantity}, มูลค่ารวม: {CalculateTotalValue():F2} บาท";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Product[] products = new Product[3];

            for (int i = 0; i < products.Length; i++)
            {
                Console.WriteLine($"Enter details for Product {i + 1}");

                products[i] = new Product();

                Console.Write("Name: ");
                products[i].Name = Console.ReadLine();

                Console.Write("Price: ");
                products[i].Price = double.Parse(Console.ReadLine());

                Console.Write("Quantity: ");
                products[i].Quantity = int.Parse(Console.ReadLine());

                Console.WriteLine();
            }

            Console.WriteLine("===== รายการสินค้าในสต็อก =====");
            double grandTotal = 0;

            foreach (Product p in products)
            {
                Console.WriteLine(p.GetInfo());
                grandTotal += p.CalculateTotalValue();
            }

            Console.WriteLine("--------------------------------");
            Console.WriteLine($"มูลค่ารวมสินค้าทั้งหมด (Grand Total): {grandTotal:F2} บาท");

            Console.ReadKey();
        }
    }
}
