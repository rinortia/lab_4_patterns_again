using System;
using StrategyPattern;
using ChainOfResponsibilityPattern;
using IteratorPattern;
using ProxyPattern;
using AdapterPattern;
using BridgePattern;

namespace Lab4Patterns
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Паттерны проектирования:\n");
            
            // Strategy
            Console.WriteLine("1. Strategy:");
            var cart = new ShoppingCart();
            cart.SetPaymentStrategy(new CreditCardPayment("1234-5678-9012-3456", "Иван"));
            cart.Checkout(1000);
            
            // Chain of Responsibility
            Console.WriteLine("\n2. Chain of Responsibility:");
            Receiver receiver = new Receiver(false, true, true);
            PaymentHandler bank = new BankPaymentHandler();
            PaymentHandler paypal = new PayPalPaymentHandler();
            bank.Successor = paypal;
            bank.Handle(receiver);
            
            // Iterator
            Console.WriteLine("\n3. Iterator:");
            Library library = new Library();
            Reader reader = new Reader();
            reader.SeeBooks(library);
            
            // Proxy
            Console.WriteLine("\n4. Proxy:");
            using(IBook book = new BookStoreProxy())
            {
                Page page1 = book.GetPage(1);
                Console.WriteLine(page1.Text);
            }
            
            // Adapter
            Console.WriteLine("\n5. Adapter:");
            Driver driver = new Driver();
            driver.Travel(new Auto());
            driver.Travel(new CamelToTransportAdapter(new Camel()));
            
            // Bridge
            Console.WriteLine("\n6. Bridge:");
            Programmer freelancer = new FreelanceProgrammer(new CPPLanguage());
            freelancer.DoWork();
            freelancer.Language = new CSharpLanguage();
            freelancer.DoWork();
            
            Console.ReadKey();
        }
    }
}
