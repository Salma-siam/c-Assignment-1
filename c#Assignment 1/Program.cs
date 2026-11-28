using System;
using System.Reflection.Metadata.Ecma335;
namespace MyProject
{
    class Program
    {static void PrintFirstBook(string[] arr,int size)
        {
            if (size!= 0)
            {
                Console.WriteLine($"the first book in our books list: {arr[0]}");
            }
            else {
                return;
                }
        }

        static void Main()
        {
            int pages = 464;
            bool isAvailable = true;
            // Q:1
            if (pages > 300)
            {
                Console.WriteLine("long book");
            }
            else
            {
                Console.WriteLine("short book");
            }
            // Q:2
            if (pages > 300 && isAvailable)
            {
                Console.WriteLine("you can borrow this book");
            }
            //Q:3
            string title = "refactoring";
            switch (title)
            {
                case ("clean code"):
                    {
                        Console.WriteLine("great choice");
                        break;
                    }
                case ("refactoring"):
                    {
                        Console.WriteLine("nice pick");
                        break;
                    }
                default:
                    {
                        Console.WriteLine("never heard of it");
                        break;

                    }
            }
            //Q:4
            string sizeLabel = (pages > 300) ? "long book" : "short book";
            //Q:5
            string[] books = { "clean code", "the pragmatic programmer", "refactoring" };
            for(int i = 0; i < books.Length; i++)
            {
                Console.WriteLine($"{i+1}. {books[i]}");
            }
            //Q:6
            int itera = 0;
            while (itera < books.Length)
            {
                Console.WriteLine(books[itera]);
                 itera++;
            }
            //Q:7
            int num = 3;
            do
            {
                Console.WriteLine("checking book");
                num--;
            } while (num > 0);
            //Q:8
            foreach( string book in books)
            {
                Console.WriteLine( book);
            }
            //Q:9
            foreach(  string book in books)
            {
                if(book== "refactoring")
                { break;  }
                else
                {
                     Console.WriteLine(book);
                }
            }
            //Q:10
            foreach (string book in books)
            {
                if (book == "the pragmatic programmer")
                { continue; }
                else
                {
                    Console.WriteLine(book);
                }
            }
            //Q:11
            PrintFirstBook(books, books.Length);
        }
    }
}
