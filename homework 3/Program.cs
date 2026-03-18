using System.Numerics;

Console.WriteLine("Hello, World!");
////task1
//public class User
//{
//public string Name;
//public string Email;
//}
//public class Customer : User
//{
//public double Balance;
//}
//public class Admin : User
//{
//public string Role;
//}




////task2
//public class Product
//{
//public string Name;
//public double Price;
//public int Stock;
//}
//public class Phone : Product
//{
//public string Brand;
//public int Storage;


//public Phone(string name, double price, int stock, string brand)
//    {
//        this.Name = name;
//        this.Price = price;
//        this.Stock = stock;
//        this.Brand = brand;
//    }
//}





////task3
//public class Order
//{
//public Customer Customer;
//public Product Product;
//public int Quantity;

//public void SifarisVer(Customer musderi, Product mehsul, int say)
//    {
//if (mehsul.Stock >= say)
//        {
//this.Customer = musderi;
//this.Product = mehsul;
//this.Quantity = say;
//mehsul.Stock -= say;

//double toplamQiymet = mehsul.Price * say;
//Console.WriteLine($"{musderi.Name}, sifariş uğurludur!");
//Console.WriteLine($"Toplam ödəniş: {toplamQiymet} AZN");
//        }
//        else
//        {
//Console.WriteLine("Not enough stock (Kifayət qədər stok yoxdur)!");
//        }
//    }
//}








////task4 ----
//lass Program
//{
//static void Main()
//{
    
//Customer museri1 = new Customer();
//museri1.Name = "Narmin";
//museri1.Email = "test@mail.com";
//museri1.Balance = 500;

    
//Phone tel = new Phone("iPhone 15", 2500, 10, "Apple");

    
//Order yeniSifaris = new Order();
//yeniSifaris.SifarisVer(museri1, tel, 2); 

    
//Console.WriteLine($"Qalan stok: {tel.Stock}"); 
//}
