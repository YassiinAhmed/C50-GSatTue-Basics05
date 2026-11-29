namespace Session05Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main
            //(outside the class). What happens, and why?

            Console.WriteLine(Book.password); // Compile Error : Because password is private
                                              // (private fields shows in the same class only not outside)

            #endregion
            
        }
    }
}
