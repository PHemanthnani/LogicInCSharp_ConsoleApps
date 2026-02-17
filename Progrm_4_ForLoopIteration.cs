using System;

class Progrm_4_ForLoopIteration
{
    public static void Run()
    {
        Console.WriteLine("For Loop Iteration...");
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine(i);
        }
        Console.WriteLine("decrement..");
        for (int i = 10; i >= 0; i--)
        {
            Console.WriteLine(i);
        }
        //Experiment with the iterator's pattern

        for (int i = 0; i < 10; i += 3)
        {
            Console.WriteLine(i);
        }

        //Use the break keyword to break the iteration statement

        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine(i);
            if (i == 7) break;
        }

        //Loop through each element of an array
        string[] names = { "Alex", "Eddie", "David", "Michael" };
        for (int i = 0; i < names.Length; i++)
        {
            Console.WriteLine(names[i]);
        }

        //Examine the limitation of the foreach statement
        string[] namez = { "Alex", "Eddie", "David", "Michael" };
        foreach (var name in names)
        {
            // Can't do this:
            //if (name == "David") name = "Sammy";
            //Cannot assign to name because it is a 'foreach iteration variable'
        }

        //Overcoming the limitation of the foreach statement using the for statement

        string[] nameq = { "Alex", "Eddie", "David", "Michael" };
        for (int i = 0; i < names.Length; i++)
            if (nameq[i] == "David") nameq[i] = "Sammy";

        foreach (var name in nameq) Console.WriteLine(name);

        //Code challenge - implement the FizzBuzz challenge rules

        for (int i = 1; i < 101; i++)
        {
            if ((i % 3 == 0) && (i % 5 == 0))
                Console.WriteLine($"{i} - FizzBuzz");
            else if (i % 3 == 0)
                Console.WriteLine($"{i} - Fizz");
            else if (i % 5 == 0)
                Console.WriteLine($"{i} - Buzz");
            else
                Console.WriteLine($"{i}");
        }

    }
}