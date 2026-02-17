using System;

class Progrm_1_BooleanExpressions
{
    public static void Run()
    {
        //What is an expression?
        /*
            An expression is any combination of values(literal or variable), operators, and methods that return a single value.
            Example:
            if(myName == "Hemanth")
            o/p:
            true or false
        */
        Console.WriteLine("a" == "A");//false
        Console.WriteLine("a" == "a");//true
        Console.WriteLine(1 == 2);//false

        string myValue = "a";
        Console.WriteLine(myValue == "a");//true

        string val1 = " a";
        string val2 = "A ";

        //ToLower & ToUpper -methods
        Console.WriteLine(val1.ToUpper() == val2);//false
        //because we can observe the spaces for that we will use the trim-method
        //trim-method
        Console.WriteLine(val1.Trim() == val2.Trim().ToLower());//true


        //Using Inequaloity Operator:
        Console.WriteLine("a" != "a");//false
        Console.WriteLine(1 != 2);//true

        //Using Comparison Operators:
        /*
            When working with numeric data types, you might want to determine if a value is larger or smaller than another value.

            Greater than >
            Less than <
            Greater than or equal to >=
            Less than or equal to <=

            Naturally, the == and != operators that you used to compare string values above will also work when comparing numeric data types.
        */
        //Examples:
        Console.WriteLine(1 > 2);
        Console.WriteLine(1 < 2);
        Console.WriteLine(1 >= 1);
        Console.WriteLine(1 <= 1);


        //Methods that return Boolean Value:
        /*
            These are some of the Methods which return bool
            Contains(),StartsWith(),EndsWith(),etc..
        */

        string pangram = "The quick brown fox jumps over a lazy dog. ";
        Console.WriteLine(pangram);
        Console.WriteLine(pangram.Contains("fox"));//true
        Console.WriteLine(pangram.Contains("cow"));//false

        // These two lines of code will create the same output
        Console.WriteLine(pangram.Contains("fox") == false);
        Console.WriteLine(!pangram.Contains("fox"));// logical negation 



        //Conditional Operator:
        /*
            The conditional operator ?: evaluates a Boolean expression and returns one of two results depending on whether the Boolean expression evaluates to true or false.  

            <evaluate this condition> ? <if condition is true, return this value> : <if condition is false, return this value>
        */

        int salAmt = 1001;
        int discount = salAmt > 1000 ? 100 : 50;
        Console.WriteLine($"SaleAmount: {salAmt}");
        Console.WriteLine($"Discount: {discount}");
        Console.WriteLine($"Discount: {(salAmt > 1000 ? 100 :50)}");


        //Code challenge: write code to display the result of a coin flip

        Random coin = new();
        int flip = coin.Next(0,2);
        Console.WriteLine((flip == 0)? "heads" : "tails"); 



        //Decision logic challenge
        /*
            In this challenge, you implement decision logic based on a series of business rules. The business rules specify the access that is granted to users based on their role-based permissions and their career level. Code branches display a different message to the user depending on their permissions and level.
        */
        string permission = "Admin|Manager";
        int level =55;
        Console.WriteLine((permission.Contains("Admin") && (level > 55 ) )? $"Welcome, Super Admin user." : ((permission.Contains("Admin") && (level <= 55 ))? "Welcome, Admin user." : ((permission.Contains("Manager") && (level >= 20 ))? "Contact an Admin for access." : ((permission.Contains("Manager") && (level < 20 ))? "You do not have sufficient privileges." : "You do not have sufficient privileges." ))));
    }
}