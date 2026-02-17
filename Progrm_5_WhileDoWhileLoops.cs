using System;
class Progrm_5_WhileDoWhileLoops
{
    public static void Run()
    {
        //Create do and while iteration loops

        //do-while statement
        /*
            The do-while statement executes a statement or a block of statements while a specified Boolean expression evaluates to true.
        */
        // do
        // {
        //     // This code executes at least one time.
        // } while (true);

        Random random = new();
        int current = random.Next(1, 11);
        // do
        // {
        //     current = random.Next(1,11);
        //     Console.WriteLine(current);
        // } while (current != 7);
        while (current >= 3)
        {
            Console.WriteLine(current);
            current = random.Next(1, 11);
        }
        Console.WriteLine($"Last Number: {current}");

        Random random1 = new();
        int current1 = random1.Next(1, 11);

        do
        {
            current1 = random1.Next(1, 11);
            if (current1 >= 8) continue;
            Console.WriteLine(current1);
        } while (current1 != 7);


        //Code challenge - write code to implement the game rules

        Random dice = new();
        int monster = 10;
        int hero = 10;
        do
        {
            int roll = dice.Next(1, 11);
            monster -= roll;
            Console.WriteLine($"Monster was damaged and lost {roll} health and now has {monster} health.");

            if (monster <= 0) continue;

            roll = dice.Next(1, 11);
            hero -= roll;
            Console.WriteLine($"Hero was damaged and lost {roll} health and now has {hero} health.");
        } while (monster > 0 && hero > 0);
        Console.WriteLine(hero > monster ? "Hero Wins!" : "Monster wins!");


        //difference between do and while statement iterations
        /*
            * The for statement: executes its body while a specified     Boolean expression (the 'condition') evaluates to true.

            * The foreach statement: enumerates the elements of a collection and executes its body for each element of the collection.

            * The do-while statement: conditionally executes its body one or more times.

            * The while statement: conditionally executes its body zero or more times.
        */

        //Manage user input during this challenge
        //If the value given by user is null it will iterate the do-while loop infinte times until the user enter different input.
        /*Ctrl+Z+Enter=null*/

        string? readResult;
        Console.WriteLine("Enter a string");
        do
        {
            readResult = Console.ReadLine();
        } while (readResult == null);

        //Example: Input should contains atleat three charcters

        string? readinput;
        bool validEntry = false;
        Console.WriteLine("Enter a stirng containing at least three charcters:");
        do
        {
            readinput = Console.ReadLine();//123
            if (readinput != null && readinput.Length >= 3)
            {
                validEntry = true;
            }
            else
            {
                Console.WriteLine("Your input is invalid, please try again.");
            }
        } while (validEntry == false);

        //TryParse() method:
        int numericValue = 0;// (or) int numericValue;
        bool validNum = false;
        validNum = int.TryParse(readinput, out numericValue);
        Console.WriteLine(numericValue);//123


        //write code that validates integer input

        Console.WriteLine("Enter an integer value between 5 and 10");
        string? read;
        int numValue = 0;
        bool validNumber = false;
        do
        {
            read = Console.ReadLine();

            if (read != null)
            {
                validNumber = int.TryParse(read, out numValue);
            }
            if (validNumber == true)
            {
                if (numValue <= 5 || numValue >= 10)
                {
                    validNumber = false;
                    Console.WriteLine($"You entered {numValue}. Please enter a number between 5 and 10.");
                }
            }
            else
            {
                Console.WriteLine("Sorry, you entered an invalid number, please try again");
            }
        } while (validNumber == false);
        Console.WriteLine($"Your input value ({numValue}) has been accepted.");

        read = Console.ReadLine();



        //write code that validates string input
        string? readResult2;
        string roleName = "";
        bool validEntry2 = false;

        do
        {
            Console.WriteLine("Enter your role name (Administrator, Manager, or User)");
            readResult2 = Console.ReadLine();
            if (readResult2 != null)
                roleName = readResult2.Trim();
            if (roleName.ToLower() == "administrator" || roleName.ToLower() == "manager" || roleName.ToLower() == "user")
            {
                validEntry2 = true;
            }
            else
            {
                Console.WriteLine($"The role name that you entered, \"{roleName}\" is not valid. ");
            }
        } while (validEntry2 == false);
        Console.WriteLine($"Your input value ({roleName}) has been accepted.");
        readResult2 = Console.ReadLine();



        //Write code that processes the contents of a string array

        string[] myStrings = new string[2] { "I like pizza. I like roast chicken. I like salad", "I like all three of the menu choices" };
        int stringsCount = myStrings.Length;

        string myString = "";
        int periodLocation = 0;

        for (int i = 0; i < stringsCount; i++)
        {
            myString = myStrings[i];
            periodLocation = myString.IndexOf('.');

            string mySentence;

            // extract sentences from each string and display them one at a time
            while (periodLocation != -1)
            {

                // first sentence is the string value to the left of the period location
                mySentence = myString.Remove(periodLocation);

                // the remainder of myString is the string value to the right of the location
                myString = myString.Substring(periodLocation + 1);

                // remove any leading white-space from myString
                myString = myString.TrimStart();

                // update the comma location and increment the counter
                periodLocation = myString.IndexOf(".");

                Console.WriteLine(mySentence);
            }

            mySentence = myString.Trim();
            Console.WriteLine(mySentence);
        }
    }
}