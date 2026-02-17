using System;

class Progrm_2_VariableScopeAndCodeBlocks
{
    public static void Run()
    {
        bool flag = true;
        if (flag)
        {
            int value = 10;
            Console.WriteLine($"Inside the code block: {value}");
        }
        //We Can't access the value outside variable beacuse it is with in the block.
        //Program.cs(7,46): error CS0103: The name 'value' does not exist in the current context; this error will be shown
        Console.WriteLine("\n\n");


        int value1 = 5;
        if (value1 > 0)
        {
            //Console.WriteLine($"Inside the code block: {value}");
            //Program.cs(6,49): error CS0165: Use of unassigned local variable 'value'
            //without assigning a  value to variabel we cannot access that..
            int value2 = 6;
            value1 += value2;
            Console.WriteLine($"Inside the code block: {value1}");
        }
        value1 = 10;
        Console.WriteLine($"Outside the code block: {value1}");


        //Remove code blocks from if statements
        // bool flag1 = true;
        // if (flag1)
        // {
        //     Console.WriteLine(flag1);
        // }
        bool flag1 = true;
        if (flag1) Console.WriteLine(flag1);

        //examples:
        Console.WriteLine("Examples for the single line statement of if");
        string name = "steve";

        if (name == "bob")
            Console.WriteLine("Found Bob");
        else if (name == "steve")
            Console.WriteLine("Found Steve");
        else
            Console.WriteLine("Found Chuck");
        //if there are more conditions it will better this way...


        //Code challenge: update problematic code in the code editor

        Console.WriteLine("\n\nCode challenge: update problematic code in the code editor");

        /*int[] numbers = { 4, 8, 15, 16, 23, 42 };

        foreach (int number in numbers)
        {
            int total;

            total += number;

            if (number == 42)
            {
                bool found = true;

            }

        }

        if (found)
        {
            Console.WriteLine("Set contains 42");

        }

        Console.WriteLine($"Total: {total}");
        */
        int[] numbers = [4, 8, 15, 16, 23, 42];

        int total = 0;
        bool found = false;
        
        foreach (int number in numbers)
        {
            total += number;
            if (number == 42)
                found = true;
        }
        if (found)
            Console.WriteLine("Set contains 42");

        Console.WriteLine($"Total: {total}");
    }
}