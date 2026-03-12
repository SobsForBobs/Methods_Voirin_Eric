namespace Methods_Voirin_Eric
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // This is a method that takes in two integers and returns the product of those integers
            Console.WriteLine("Please enter a whole number!");
            // We have to convert the string that is returned from Console.ReadLine() into an integer using Convert.ToInt32()
            int x = Convert.ToInt32(Console.ReadLine());
            // We can then pass those integers into the Multiply method and print the result to the console
            Console.WriteLine("Please enter another whole number!");
            // We have to convert the string that is returned from Console.ReadLine() into an integer using Convert.ToInt32()
            int y = Convert.ToInt32(Console.ReadLine());
            // We can then pass those integers into the Multiply method and print the result to the console
            Console.WriteLine(Multiply(x,y));
            // This is a method that takes in a string and prints a welcome message to the console
            Console.WriteLine("What is tu llamos!");
            // We can then pass the string that is returned from Console.ReadLine() into the WelcomeUser method to print a welcome message to the console
            string name = Console.ReadLine();
            // We can then pass the string that is returned from Console.ReadLine() into the WelcomeUser method to print a welcome message to the console
            WelcomeUser(name);
            // This is a method that takes in no parameters and prints a goodbye message to the console
            Goodbye();
        }


        // This is a method that takes in two integers and returns the product of those integers
        static int Multiply(int num1, int num2)
        {
            // We can then return the product of those integers
            return num1 * num2;
        }

        // This is a method that takes in a string and prints a welcome message to the console
        static void WelcomeUser(string username)
        {
            // We can then print a welcome message to the console using the string that is passed in as a parameter
            Console.WriteLine($"Welcome {username}! It is nice to make your acquaintance");
        }
        // This is a method that takes in no parameters and prints a goodbye message to the console
        static void Goodbye()
        {
            // We can then print a goodbye message to the console
            Console.WriteLine("Have a fantastic day! Goodbye!");)
        }
    }
}
