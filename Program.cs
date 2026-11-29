using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //  Q1
            Console.WriteLine("Q1");
            int pages = 464;
            if (pages > 300)
            {
                Console.WriteLine("Long Book");
            }
            else
            {
                Console.WriteLine("Short Book");
            }
            Console.WriteLine();
            //  Q2
            Console.WriteLine("Q2");
           
            bool isAvailable = true;

            if (pages > 300 && isAvailable == true)
            {
                Console.WriteLine("You can borrow this book");
            }
            Console.WriteLine();
            // Q3
            Console.WriteLine("Q3");
            string title = "Refactoring";

            switch (title)
            {
                case "Clean Code":
                    Console.WriteLine("Great choice!");
                    break;

                case "Refactoring":
                    Console.WriteLine("Nice pick!");
                    break;

                default:
                    Console.WriteLine("Never heard of it");
                    break;
            }
            Console.WriteLine();
            //Q4
            Console.WriteLine("Q4");

            string sizeLabel = pages > 300 ? "Long Book" : "Short Book";

            Console.WriteLine(sizeLabel);
            Console.WriteLine();
            //Q5
            Console.WriteLine("Q5");
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            for (int a = 0; a < books.Length; a++)
            {
                Console.WriteLine((a + 1) + ". " + books[a]);
            }
            Console.WriteLine();
            //Q6

            Console.WriteLine("Q6");

            int j = 0;

            while (j < books.Length)
            {
                Console.WriteLine(books[j]);
                j++;
            }
            Console.WriteLine();
            //Q7
            Console.WriteLine("Q7");
            int i = 0;

            do
            {
                Console.WriteLine("Checking book...");
                i++;
            }
            while (i < 3);
            Console.WriteLine();
            //Q8

            Console.WriteLine("Q8");
            foreach (string book in books)
            {
                Console.WriteLine(book);
            }
            Console.WriteLine();
            //Q9
            Console.WriteLine("Q9");

            foreach (string book in books)
            {
                if (book == "The Pragmatic Programmer")
                {
                    continue;
                }

                Console.WriteLine(book);
            }
            Console.WriteLine();
            //Q10

            Console.WriteLine("Q10");

            foreach (string book in books)
            {
                if (book == "The Pragmatic Programmer")
                {
                    continue;
                }

                Console.WriteLine(book);
            }
            Console.WriteLine();
            //Q11
            Console.WriteLine("Q11");

            void PrintFirstBook()
            {
                if (books.Length == 0)
                {
                    return;
                }

                Console.WriteLine(books[0]);
            }
            PrintFirstBook();

        }
    }
}
