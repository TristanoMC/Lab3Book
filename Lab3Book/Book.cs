using System;

namespace Lab3Book
{
    public class Book
    {
        private string title = "";


        public string Title
        {
            get { return title; }
            set { title = value; }
        }

      
        public string Author { get; set; } = "";
        public int Pages { get; set; }
        public bool IsBorrowed { get; set; }


        public void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"Pages: {Pages}");
            Console.WriteLine($"Borrowed: {IsBorrowed}");
        }

       
        public void BorrowBook()
        {
            IsBorrowed = true;
            Console.WriteLine($"{Title} has been borrowed.");
        }
    }
}