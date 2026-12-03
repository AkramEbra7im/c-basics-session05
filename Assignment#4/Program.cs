using System;

public enum Genre
{
    Fiction,
    NonFiction,
    Science
}

public class Book
{
    private string password = "secret";
    internal int copiesInStock = 5;
    public string Title = "";

    public Genre Genre { get; set; }
}

class Program
{
    static void Main()
    {
        Book book = new Book();

        // Q01
        // This gives an error because password is private in Book.
        // Console.WriteLine(book.password);

        // Q02
        // It prints 5 because both classes are in the same project.
        Console.WriteLine(book.copiesInStock);

        // Q03
        book.Title = "Clean Code";
        Console.WriteLine(book.Title);

        // Q04
        book.Genre = Genre.Science;
        Console.WriteLine(book.Genre);

        // Q05
        Console.WriteLine((int)Genre.Fiction);
        Console.WriteLine((int)Genre.NonFiction);
        Console.WriteLine((int)Genre.Science);

        // Q06
        int genreNumber = 1;
        Genre genreFromNumber = (Genre)genreNumber;
        Console.WriteLine(genreFromNumber);

        // Q07
        Genre genre = Genre.Fiction;
        string genreName = genre.ToString();
        Console.WriteLine(genreName);

        // Q08
        string genreText = "Science";
        Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);
        Console.WriteLine(parsedGenre);

        // Q09
        genreText = "Mystery";
        if (Enum.TryParse<Genre>(genreText, out Genre attemptedGenre))
        {
            Console.WriteLine(attemptedGenre);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }
    }
}
