using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp21
{
    public class Book
    {
        public string Title;
        public string Author;
        public int Year;

        public Book()
        {
            Title = "Неизвестно";
            Author = "Неизвестен";
            Year = 0;
        }

        public Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
            Year = 2024;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Книга: {Title}, Автор: {Author}, Год: {Year}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Book b1 = new Book();
            Book b2 = new Book("Война и мир", "Лев Толстой", 1869);
            Book b3 = new Book("Преступление и наказание", "Достоевский");

            b1.DisplayInfo();
            b2.DisplayInfo();
            b3.DisplayInfo();

            Console.ReadLine();
        }
    }
}
