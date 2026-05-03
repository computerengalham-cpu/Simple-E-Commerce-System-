using System; //تشغيل Console
using System.Collections.Generic; //استخدام List
namespace project1
{
    class Product
    {
        public int Id;
        public string Name;
        public double Price;
        public int Quantity;
    }
    internal class Program
    {
        static List<Product> products = new List<Product>();
        static List<Product> cart = new List<Product>();

        static void Main(string[] args)
        {
            while (true) //كرّر البرنامج إلى ما لا نهاية القائمة
                         //(Menu) راح تظهر مرة وراء مرة
                //إلين المستخدم يختار Exit
            {
                Console.WriteLine("\n1. Add Product");
                Console.WriteLine("2. View Products");
                Console.WriteLine("3. Search Product");
                Console.WriteLine("4. Add to Cart");
                Console.WriteLine("5. View Cart");
                Console.WriteLine("6. Checkout");
                Console.WriteLine("7. Exit");

                try
                {
                    int choice = int.Parse(Console.ReadLine()); //يقرأ إدخال المستخدم يحوله إلى رقم (int)

                    switch (choice)
                    {
                        case 1: AddProduct(); break;
                        case 2: ViewProducts(); break;
                        case 3: SearchMenu(); break;
                        case 4: AddToCart(); break;
                        case 5:
                            if (cart.Count == 0) //إذا السلة فاضية
                                Console.WriteLine("Cart is empty");
                            else
                                ViewCartRecursive(0); //يعرض السلة باستخدام recursion
                            break;
                        case 6: Checkout(); break;//يحسب المجموع ويدفع
                        case 7: return;//يوقف الـ while
                        default: Console.WriteLine("Invalid choice"); break; //لو المستخدم كتب رقم غلط
                    }
                }
                catch
                {
                    Console.WriteLine("Invalid input!");//لو المستخدم كتب حرف
                }

            }
        }
        // ================= Add Product =================
        static void AddProduct()
        {
            try
            {
                Product p = new Product();//إنشاء منتج جديد

                Console.Write("Id: ");
                p.Id = int.Parse(Console.ReadLine());

                Console.Write("Name: ");
                p.Name = Console.ReadLine();

                Console.Write("Price: ");
                p.Price = double.Parse(Console.ReadLine());

                Console.Write("Quantity: ");
                p.Quantity = int.Parse(Console.ReadLine());

                products.Add(p);//إضافة المنتج للقائمة List

                Console.WriteLine($"Product {p.Name} added successfully!");//رسالة نجاح,استخدمنا string interpolation
            }
            catch //لو المستخدم كتب غلط (حروف بدل أرقام) ما ينهار البرنامج
            {
                Console.WriteLine("Error adding product!");
            }
        }

        // ================= View Products =================
        static void ViewProducts() //عرض كل المنتجات الموجودة في القائمة products,يعني أي شيء أضفته في AddProduct() هنا يظهر لك
        {
            if (products.Count == 0)//التحقق من القائمة,إذا ما فيه منتجات
            {
                Console.WriteLine("No products available.");
                return;
            }

            foreach (var p in products) //لو فيها منتجات,هذا حلقة تمر على كل المنتجات,كل مرة يعطيك منتج واحد
            {
                Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}, Qty: {p.Quantity}");
            }
        }

        // ================= Search Menu =================
        static void SearchMenu()//نبحث عن منتج
        {
            Console.WriteLine("1. Search by ID");//إمّا بالـ ID
            Console.WriteLine("2. Search by Name");//أو بالـ Name

            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                Console.Write("Enter ID: ");
                int id = int.Parse(Console.ReadLine());

                Product p = SearchProduct(id);

                if (p != null)
                    Console.WriteLine($"Found: {p.Name} - {p.Price}");
                else
                    Console.WriteLine("Product not found!");
            }
            else if (choice == 2)
            {
                Console.Write("Enter Name: ");
                string name = Console.ReadLine();

                Product p = SearchProduct(name);

                if (p != null)
                    Console.WriteLine($"Found: {p.Name} - {p.Price}");
                else
                    Console.WriteLine("Product not found!");
            }
        }
        // ================= Overloading =================
        static Product SearchProduct(int id)
        {
            foreach (var p in products)
            {
                if (p.Id == id)
                    return p;
            }
            return null;
        }

        static Product SearchProduct(string name)
        {
            foreach (var p in products)
            {
                if (p.Name.ToLower() == name.ToLower())
                    return p;
            }
            return null;
        }
        // ================= out =================
        static bool TryFindProduct(int id, out Product found)
        {
            found = null;

            foreach (var p in products)
            {
                if (p.Id == id)
                {
                    found = p;
                    return true;
                }
            }
            return false;
        }
        // ================= Add to Cart =================
        static void AddToCart()
        {
            try
            {
                Console.Write("Enter product ID: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Quantity: ");
                int qty = int.Parse(Console.ReadLine());

                if (TryFindProduct(id, out Product p))
                {
                    if (p.Quantity >= qty)
                    {
                        UpdateQuantity(ref p.Quantity, qty);

                        cart.Add(new Product
                        {
                            Id = p.Id,
                            Name = p.Name,
                            Price = p.Price,
                            Quantity = qty
                        });

                        Console.WriteLine("Added to cart!");
                    }
                    else
                    {
                        Console.WriteLine("Insufficient quantity!");
                    }
                }
                else
                {
                    Console.WriteLine("Product not found!");
                }
            }
            catch
            {
                Console.WriteLine("Error adding to cart!");
            }
        }
        // ================= ref =================
        static void UpdateQuantity(ref int stock, int qty)
        {
            stock -= qty;
        }
        // ================= Recursion =================
        static void ViewCartRecursive(int index)
        {
            if (index >= cart.Count)
                return;

            var item = cart[index];
            Console.WriteLine($"{item.Name} - {item.Quantity} x {item.Price}");

            ViewCartRecursive(index + 1);
        }
        // ================= Checkout =================
        static void Checkout()
        {
            if (cart.Count == 0)
            {
                Console.WriteLine("Cart is empty!");
                return;
            }

            double total = 0;

            foreach (var item in cart)
            {
                total += item.Price * item.Quantity;
            }

            Console.WriteLine($"Total Price: {total}");
            cart.Clear();
        }
    }

}
