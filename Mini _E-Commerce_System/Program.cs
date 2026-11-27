namespace Mini__E_Commerce_System
{
    internal class Program
    {
        enum OrderStatus
        {
            Pending,
            Processing,
            Shipped,
            Delivered
        }
        struct Product
        {
            string productName;
            int stock;
            double price;
            public Product(string name, int stock, double price)
            {
                this.ProductName = name;
                this.Stock = stock;
                this.Price = price;
            }
            public string ProductName { get => productName; set => productName = value; }
            public int Stock { get => stock; set => stock = value; }
            public double Price { get => price; set => price = value; }
        }
        static List<Product> products = new List<Product> { };
        static Dictionary<string, double> orderDetails = new Dictionary<string, double> { };
        static void Start()
        {
            Console.Write("Name => ");
            string name = Console.ReadLine();
            Console.WriteLine($"Welcome, {name} ✌️");

            for (int i = 0; i < products.Count; i++)
            {
                Console.Write($"{i + 1} - {products[i].ProductName}");
                Console.Write($" / Price => {products[i].Price}");
                Console.WriteLine($" / Available Count => {products[i].Stock}");
            }
        }
        static void Order()
        {
            while (true)
            {
                Console.Write("Product => ");
                string product = Console.ReadLine();
                while (true)
                {
                    bool ch = true;
                    for (int i = 0; i < products.Count; i++)
                    {
                        if (products[i].ProductName == product)
                        {
                            ch = false;
                            while (true)
                            {
                                Console.Write("Count => ");
                                int.TryParse(Console.ReadLine(), out int count);
                                if (products[i].Stock >= count)
                                {
                                    var p = products[i];
                                    orderDetails.Add(products[i].ProductName, count * products[i].Price);
                                    p.Stock -= count;
                                    products[i] = p;
                                    break;
                                }
                                else Console.WriteLine("This Count is Not Available!");
                            }
                            Console.WriteLine("Order Again? (1 => Yes/ 0 => No)");
                            int.TryParse(Console.ReadLine(), out int answer);
                            if (answer == 0) return;
                            break;
                        }
                    }
                    if (ch) Console.WriteLine("This Product is Not Exist in List!");
                    break;
                }
            }
        }
        static double TotalCost(double? dis = null)
        {
            double total = 0;
            foreach (var order in orderDetails)
            {
                total += order.Value;
            }
            if (dis.HasValue) total -= total * dis.Value;
            return total;
        }
        static void OrderDetails()
        {
            OrderStatus status = OrderStatus.Processing;
            Console.WriteLine("==================== Order Details ====================");
            foreach (var order in orderDetails)
            {
                Console.WriteLine($"Order Name => {order.Key}\nPrice => {order.Value}$");
                Console.WriteLine("********************");
            }
            Console.WriteLine("============================");
            Console.WriteLine($"Total Price => {TotalCost()}$");
            Console.WriteLine($"Order Status: {status} 📦");
        }
        static void Main(string[] args)
        {
            Product p1 = new Product("Infinix", 5, 100);
            products.Add(p1);
            Product p2 = new Product("ASUS", 4, 150);
            products.Add(p2);
            Product p3 = new Product("OPPO", 10, 200);
            products.Add(p3);
            Product p4 = new Product("Sumsung", 7, 300);
            products.Add(p4);
            Product p5 = new Product("iPhone", 15, 1000);
            products.Add(p5);

            Start();
            Order();
            OrderDetails();
        }
    }
}
