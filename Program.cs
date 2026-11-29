namespace Session05Task
{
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
            Book k = new Book();
            Console.WriteLine(k.copiesInStock); // Yes, Because internal access modifier is accessible
                                                // in the same project, Book.cs and Program.cs in the same project (assembly)
            // Output: 5
            #endregion

    }
    }
}
