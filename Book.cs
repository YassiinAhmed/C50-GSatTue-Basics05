using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Session05Task
{
    internal class Book
    {
        #region Question 1-Field
        //Add a private string password = "secret"; field to a Book class. Try to print it from Main
        //(outside the class). What happens, and why?
        private string password = "secret";

        #endregion
        #region Question 2-Field
        //Add an internal int copiesInStock = 5; field to Book.Print it from Main.Does it compile? Why?
        internal int copiesInStock = 5;

        #endregion
        #region Question 3-Field
        //Add a public string Title; field to Book. Set it and print it from Main.
        public string Title;
        #endregion
        #region Question 4-Field
        //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
        //assign it Genre.Science, and print it.
        public Genre genre;

        #endregion
    }
}
