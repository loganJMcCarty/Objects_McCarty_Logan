namespace Objects_McCarty_Logan
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //What the brand and type of the coputers are ture to be used in the console.
            Computer myComputer = new Computer("apple", "All-in-One", true);
            IBootUp myBootUp = myComputer;
            Console.WriteLine(myComputer.Equals(myBootUp));

            Computer myOtherComputer = new Computer("apple", "All-in-One", true);
            Console.WriteLine(myComputer.Equals(myOtherComputer));

            String myString = myComputer.ToString();
            string myotherstring = myString;

            myString = "Hi!";

            Console.WriteLine(myString);
            Console.WriteLine(myotherstring);

            // detects if the computer if the IsOn is true
            Console.WriteLine(myString == myComputer.ToString());
            Console.WriteLine(myString == myOtherComputer.ToString());

            Console.WriteLine(myComputer.GetType());
            Console.WriteLine(myBootUp.GetType());

           // detects if the computer if the IsOn is false
            myOtherComputer.PowerOnOff();

            Console.WriteLine(myString == myOtherComputer.ToString());
            Console.WriteLine(myString);
            Console.WriteLine(myComputer.ToString());

            Console.WriteLine(myString.Contains('i'));

            Console.WriteLine(myString.ToUpper());

        }
    }
}
