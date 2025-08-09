namespace BroCodeConditionalOperator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //conditional operator = used in conditional assignment if a condition is true/falsse

            // (condition) ? x : y

            //program to check the temperature outside and display a message accordingly

            double temperature = 20;
            String message;

            // Using if-else statements is the same as conditional operator
            /*
            if (temperature >= 15)
            {
                message = "It's a hot day!";
            }
            else if (temperature >= 10)
            {
                message = "It's a cold day!";
            }
            else
            {
                message = "It's a lovely day!";
            }
            */

            // Below are 2 ways of the same statements using conditional operator
            /*
            message = (temperature >= 15) ? "It's a hot day!" : "It's a cold day!";
            */

            Console.WriteLine((temperature >= 15) ? "It's a hot day!" : "It's a cold day!");

            Console.ReadKey();
        }
    }
}
