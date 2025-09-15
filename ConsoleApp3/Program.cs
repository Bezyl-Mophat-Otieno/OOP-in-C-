using Microsoft.VisualBasic.CompilerServices;

namespace ConsoleApp3;

class Program
{
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount("Bezyl Mophat", 2000);
        Console.WriteLine($"Bank Account  Owner: {account.Owner}");
        Console.WriteLine($"Bank Account  Owner: {account.Balance}");
        account.Deposit(5000);
        Console.WriteLine($"Bank Account  Owner: {account.Owner}");
        Console.WriteLine($"Bank Account  Owner: {account.Balance}");
        account.Widthraw(7000);
        Console.WriteLine($"Bank Account  Owner: {account.Owner}");
        Console.WriteLine($"Bank Account  Owner: {account.Balance}");
        if (!account.Widthraw(5000))
        {   
            Console.WriteLine($"insufficient  Funds, current account balance is {account.Balance} for {account.Owner}");
        }

        Temprature temp = new(90);
        temp.Farenheit = 300;
        Console.WriteLine($"Current temp in degrees Celcius: {temp.Celcius}");

        OrderItem item1 = new(Guid.NewGuid(), "Shoes", 1000);
        OrderItem item2 = new(Guid.NewGuid(), "Maasai Shukas", 509);
        OrderItem item3 = new(Guid.NewGuid(), "Leather Jacket", 250);
        
        Order order = new Order();
        order.AddItem(item1);
        order.AddItem(item2);
        order.AddItem(item3);
        
        foreach (var orderItem in order.OrderItems)
        {
            Console.WriteLine($"Item Product Id: {orderItem.Id}");
            Console.WriteLine($"Item Product Name: {orderItem.ProductName}");
            Console.WriteLine($"Item Cost: {orderItem.TotalAmount}");
            
        }
        Console.WriteLine($"Total Amount ${order.GetTotalAmount()}");


    }
}