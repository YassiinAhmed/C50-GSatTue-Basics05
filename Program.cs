using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;

namespace Session05Task
{
    #region Question 4 ENUM
    //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
    //assign it Genre.Science, and print it.

    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    #endregion

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            ////Add a private string password = "secret"; field to a Book class. Try to print it from Main
            ////(outside the class). What happens, and why?

            //Console.WriteLine(Book.password); // Compile Error : Because password is private
            //                                  // (private fields shows in the same class only not outside)

            #endregion
            #region Question 2
            //Add an internal int copiesInStock = 5; field to Book.Print it from Main.Does it compile? Why?
            Book b = new Book();
            //Console.WriteLine(k.copiesInStock); // Yes, Because internal access modifier is accessible
            // in the same project, Book.cs and Program.cs in the same project (assembly)
            // Output: 5
            #endregion
            #region Question 3
            // Add a public string Title; field to Book. Set it and print it from Main.
            //b.Title = "C# Session 05";
            //Console.WriteLine(b.Title);
            #endregion
            #region Question 4
            //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
            //assign it Genre.Science, and print it.
            //b.genre = Genre.Science;
            //Console.WriteLine(b.genre);
            #endregion
            #region Question 5
            // Using the Genre enum above, print the underlying int value of
            //Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
            //Console.WriteLine((int)Genre.Fiction); // 0
            //Console.WriteLine((int)Genre.NonFiction); // 1
            //Console.WriteLine((int)Genre.Science); // 2

            #endregion
            #region Question 6
            //Given int genreNumber = 1;, cast it into a Genre value and print the result.
            //int genreNumber = 1;
            //Console.WriteLine((Genre)genreNumber); // NonFiction
            #endregion
            #region Question 7
            //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
            //Genre genre = Genre.Fiction;
            //string genrestr = genre.ToString();
            //Console.WriteLine(genrestr);  // Fiction 
            #endregion
            #region Question 8
            //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
            //print the result.
            //string genreText = "Science";
            //Genre genre = (Genre)Enum.Parse(typeof(Genre), genreText);
            //Console.WriteLine(genre); // Science

            #endregion
            #region Question 9
            //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
            //attempt the conversion.Print "Unknown genre" if it fails
            string genreText = "Mystery";
            if (Enum.TryParse(genreText, out Genre genre))
            {
                Console.WriteLine(genre);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
            #endregion


        }
    }
}
