using System;
using System.Collections.Generic;

public class Book
{
    public string ISBN { get; set; }
    public string Title { get; set; }
    public string[] Authors { get; set; }
    public DateTime PublicationDate { get; set; }
    public decimal Price { get; set; }

    public Book(string _ISBN, string _Title, string[] _Authors, DateTime _PublicationDate, decimal _Price)
    {
        ISBN = _ISBN;
        Title = _Title;
        Authors = _Authors;
        PublicationDate = _PublicationDate;
        Price = _Price;
    }

    public override string ToString()
    {
        return $"ISBN: {ISBN}, Title: {Title}, Authors: {string.Join(", ", Authors)}, Publication Date: {PublicationDate.ToShortDateString()}, Price: {Price:C}";
    }
}

public class BookFunctions
{
    public static string GetTitle(Book B)
    {
        return B.Title;
    }

    public static string GetAuthors(Book B)
    {
        return string.Join(", ", B.Authors);
    }

    public static string GetPrice(Book B)
    {
        return B.Price.ToString("C");
    }
}

// User-defined delegate for case (a)
public delegate string BookFunctionDelegate(Book B);

public class LibraryEngine
{
    // Case (a): Using user-defined delegate
    public static void ProcessBooksWithDelegate(List<Book> blist, BookFunctionDelegate fPtr)
    {
        foreach (Book B in blist)
        {
            Console.WriteLine(fPtr(B));
        }
    }

    // Case (b): Using built-in Func delegate
    public static void ProcessBooks(List<Book> blist, Func<Book, string> fPtr)
    {
        foreach (Book B in blist)
        {
            Console.WriteLine(fPtr(B));
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<Book> books =
        [
            new Book("123-456", "C# Programming", ["Mohamed Arafa", "Ahmed Mofreh"],
                new DateTime(2020, 1, 15), 49.99m),
            new Book("789-012", "Advanced C#", ["Mohamed Samir"], new DateTime(2021, 5, 20), 59.99m)
        ];

        // Case (a): Using user-defined delegate
        Console.WriteLine("Case (a): Using user-defined delegate - GetTitle");
        BookFunctionDelegate titleDelegate = BookFunctions.GetTitle;
        LibraryEngine.ProcessBooksWithDelegate(books, titleDelegate);

        // Case (b): Using built-in Func delegate
        Console.WriteLine("\nCase (b): Using built-in delegate - GetAuthors");
        LibraryEngine.ProcessBooks(books, BookFunctions.GetAuthors);

        // Case (c): Anonymous method (GetISBN)
        Console.WriteLine("\nCase (c): Using anonymous method - GetISBN");
        LibraryEngine.ProcessBooks(books, delegate(Book B) { return B.ISBN; });

        // Case (d): Lambda expression (GetPublicationDate)
        Console.WriteLine("\nCase (d): Using lambda expression - GetPublicationDate");
        LibraryEngine.ProcessBooks(books, b => b.PublicationDate.ToShortDateString());
        
        // Note: I used to get "ambiguous invocation" error so i asked chatgpt how to solve it and it told me to rename the ProcessBooks func
    }
}