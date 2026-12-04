using System;

namespace Lab3Book
{
    internal class Program
    {
        static void Main(string[] args)
        {
    
            Book book1 = new Book();
            book1.Title = "The Hobbit";
            book1.Author = "J.R.R. Tolkien";
            book1.Pages = 310;

       
            Book book2 = new Book();
            book2.Title = "The Little Prince";
            book2.Author = "Antoine de Saint-Exupery";
            book2.Pages = 96;

            Console.WriteLine("=== Book 1 ===");
            book1.DisplayInfo();

            Console.WriteLine("\n=== Book 2 ===");
            book2.DisplayInfo();

            Console.WriteLine("\n=== Borrowing Book 1 ===");
            book1.BorrowBook();
            book1.DisplayInfo();
        }
    }
}