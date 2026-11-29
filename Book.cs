using System;
using System.Collections.Generic;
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
        
    }
}
