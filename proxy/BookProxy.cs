using System;
using System.Collections.Generic;
using System.Linq;

namespace ProxyPattern
{
    class Program
    {
        static void Main(string[] args)
        {
            using(IBook book = new BookStoreProxy())
            {
                Page page1 = book.GetPage(1);
                Console.WriteLine(page1.Text);
                Page page2 = book.GetPage(2);
                Console.WriteLine(page2.Text);
                page1 = book.GetPage(1);
                Console.WriteLine(page1.Text);
            }
             
            Console.Read();
        }
    }
    
    class Page
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public string Text { get; set; }
    }
 
    interface IBook : IDisposable
    {
        Page GetPage(int number);
    }
 
    class BookStore : IBook
    {
        public BookStore()
        {
        }
        
        public Page GetPage(int number)
        {
            Console.WriteLine($"Загрузка страницы {number} из базы данных");
            return new Page { Number = number, Text = $"Текст страницы {number}" };
        }
 
        public void Dispose()
        {
            Console.WriteLine("Закрытие соединения с базой данных");
        }
    }
 
    class BookStoreProxy : IBook
    {
        List<Page> pages;
        BookStore bookStore;
        public BookStoreProxy()
        {
            pages = new List<Page>();
        }
        
        public Page GetPage(int number)
        {
            Page page = pages.FirstOrDefault(p => p.Number == number);
            if (page == null)
            {
                if (bookStore == null)
                    bookStore = new BookStore();
                page = bookStore.GetPage(number);
                pages.Add(page);
            }
            else
            {
                Console.WriteLine($"Страница {number} загружена из кэша");
            }
            return page;
        }
 
        public void Dispose()
        {
            if(bookStore != null)
                bookStore.Dispose();
        }
    }
}
