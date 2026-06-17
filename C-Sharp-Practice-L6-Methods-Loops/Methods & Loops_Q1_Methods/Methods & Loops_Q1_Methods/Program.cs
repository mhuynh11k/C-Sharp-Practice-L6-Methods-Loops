//---------------------------------------------------------------------
// Part 1: Displaying a Welcome Message
// Create a user-defined function to display a welcome message.
// Hint: Define a function named DisplayWelcomeMessage() that prints the welcome message to the console.
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;
using System;
// class Program
// {
//     public static void Main()
//     {
//         DisplayWelcomeMessage();
//     }

//     public static void DisplayWelcomeMessage()
//     {
//         Console.WriteLine("Hello World");
//     }
// }
//---------------------------------------------------------------------
// Part 2: Personalized Welcome Message
// Create a user-defined function with parameters to personalize a welcome message.
// Hint: Define a function named PersonalizedWelcomeMessage() that takes a name as a parameter and prints a personalized welcome message to the console.


// class Program
// {
//     public static void Main()
//     {
//         PersonalMessage("Toan");
//     }
//     static void PersonalMessage(string name)
//     {
//         Console.WriteLine($"my name is { name}");
//     }
// }
//---------------------------------------------------------------------
// Part 3: Calculating the Sum of Two Numbers
// Create a user-defined function to calculate the sum of two numbers.
// Hint: Define a function named CalculateSum() that takes two parameters, adds them, and returns the result.
// class Program
// {
//     public static void Main()
//     {
//         Console.Write("So dau tien la: ");
//         int num1 = int.Parse(Console.ReadLine());
//         Console.Write("So thu hai la: ");
//         int num2 = int.Parse(Console.ReadLine());

//         CalculateSum(num1, num2);
//     }
//     static void CalculateSum(int a , int b )
//     {
//       int sum = a + b;
//       Console.WriteLine($"Tong hai so la: {sum}");
//     }
// }
//---------------------------------------------------------------------
// Part 4: Counting Spaces in a String
// Create a user-defined function to count the number of spaces in a string.
// Hint: Define a function named CountSpaces() that takes a string as a parameter, counts the number of spaces, and returns the count.
// class Program
// {
//     public static void Main()
//     {
//         Console.Write("nhap chuoi: ");
//         string myWord = Console.ReadLine();
//         CountSpace(myWord);
//     }
//     static void CountSpace(string myWord)
//     {
//         int count = 0;
//         foreach (char c in myWord)
//         {
//             if(c ==' ')
//             {
//                 count++;
//             }
//         }
//         Console.WriteLine($"So khoang trang trong chuoi la: {count}");
//     }
// }
//---------------------------------------------------------------------
// Part 5: Calculating the Sum of Elements in an Array
// Create a user-defined function to calculate the sum of elements in an array.
// Hint: Define a function named CalculateArraySum() that takes an array as a parameter, calculates the sum of its elements, and returns the sum.
// class Program
// {
//     public static void Main()
//     {
//         int[] nums = {25, 30, 45, 50};
//         int sum = CalculateArraySum(nums);
//         Console.WriteLine($"Tong cua cac so trong mang la: {sum}");
//     }
//     static int CalculateArraySum(int[] array)
//     {
//         int sum = 0;
//         foreach (int num in array)
//         {
//             sum += num;
//         }
//         return sum;
//     }
// }
//---------------------------------------------------------------------
// Part 6: Swapping Two Integer Numbers
// Create a user-defined function to swap two integer numbers.
// Hint: Define a function named SwapNumbers() that takes two integer parameters, swaps their values, and prints the updated values to the console.
// class Program
// {
//     public static void Main()
//     {
//         Console.Write("So tu nhien dau tien: ");
//         int a = int.Parse(Console.ReadLine());

//         Console.Write("So tu nhien thu 2: ");
//         int b = int.Parse(Console.ReadLine());

//         Console.WriteLine($"Thu tu TRUOC khi swap la: a = {a}, b = {b}");
//         SwapNumbers(ref a, ref b);
//         Console.WriteLine($"Thu tu SAU khi swap la: a = {a}, b = {b}");



//     }
//     static void SwapNumbers(ref int x, ref int y)
//     {
//         int temp = x;
//         x = y;
//         y = temp;

//     }
// }
//---------------------------------------------------------------------
// Part 7: Calculating Exponentiation
// Create a user-defined function to calculate the result of raising an integer number to another.
// // Hint: Define a function named CalculateExponent() that takes two integer parameters (base and exponent), calculates the result, and prints it to the console.
// class Program
// {
//     public static void Main()
//     {
//         Console.Write("nhap so tu nhien: ");
//         int num = int.Parse(Console.ReadLine());
//         Console.Write("nhap so mu: ");
//         int numex = int.Parse(Console.ReadLine());
//         CalculateExponent(num, numex);
//     }
//     static void CalculateExponent(int num, int numex)
//     {
//         // int result = 1;
//         // for (int i = 0; i < numex; i++)
//         // {
//         //     result *= num;
//         // }
//         double result = Math.Pow(num,numex);
//         Console.WriteLine($"{num}^{numex} = {result}");
//     }
// }
//---------------------------------------------------------------------
// Part 8: Displaying the Fibonacci Sequence
// Create a user-defined function to display the Fibonacci sequence up to a specified number of terms.
// Hint: Define a function named DisplayFibonacciSequence() that takes an integer parameter (number of terms), calculates and prints the Fibonacci sequence to the console.


// class Program
// {
//     public static void Main()
//     {
//         Console.Write("Nhap so luong phan tu Fibonacci: ");
//         int terms = int.Parse(Console.ReadLine());

//         DisplayFibonacciSequence(terms);
//     }

//     static void DisplayFibonacciSequence(int terms)
//     {
//         int first = 0;
//         int second = 1;

//         Console.Write("Fibonacci Sequence: ");

//         for (int i = 0; i < terms; i++)
//         {
//             Console.Write(first + " ");

//             int next = first + second;
//             first = second;
//             second = next;
//         }
//     }
// }
//---------------------------------------------------------------------
// Part 9: Checking Prime Numbers
// Create a user-defined function to check whether a number is prime or not.
// Hint: Define a function named CheckPrimeNumber() that takes an integer parameter, checks if it's prime, and prints the result to the console.


// class Program
// {
//     public static void Main()
//     {
//         Console.Write("Nhap mot so: ");
//         int number = int.Parse(Console.ReadLine());

//         CheckPrimeNumber(number);
//     }

//     static void CheckPrimeNumber(int number)
//     {
//         bool isPrime = true;

//         if (number <= 1)
//         {
//             isPrime = false;
//         }
//         else
//         {
//             for (int i = 2; i < number; i++)
//             {
//                 if (number % i == 0)
//                 {
//                     isPrime = false;
//                     break;
//                 }
//             }
//         }

//         if (isPrime)
//         {
//             Console.WriteLine($"{number} la so nguyen to.");
//         }
//         else
//         {
//             Console.WriteLine($"{number} khong phai la so nguyen to.");
//         }
//     }
// }
//---------------------------------------------------------------------
// Part 10: Calculating the Sum of Individual Digits
// Create a user-defined function to calculate the sum of individual digits of a given number.
// Hint: Define a function named CalculateDigitSum() that takes an integer parameter, calculates the sum of its digits, and prints the result to the console.


//class Program
//{
//    public static void Main()
//    {
//        Console.Write("Nhap mot so: ");
//        int number = int.Parse(Console.ReadLine());

//        CalculateDigitSum(number);
//    }

//    static void CalculateDigitSum(int number)
//    {
//        int sum = 0;

//        while (number > 0)
//        {
//            int digit = number % 10; 
//            sum += digit;
//            number /= 10;
//        }

//        Console.WriteLine($"Tong cac chu so = {sum}");
//    }
//}
//---------------------------------------------------------------------
// Part 11: Testing Named Parameters in C#
// Write a C# program that defines a method called "DisplayInfo" that takes two parameters: "name" and "age".
// Use named parameters to call the "DisplayInfo" method with the parameter values "name"="John" and "age"=30.
// Hint: Define the method "DisplayInfo" with parameters "name" and "age", then call it using named parameters.
//class Program
//{
//    public static void Main()
//    {
//        DisplayInfo(name: "Toan", age: 36);
//    }

//    static void DisplayInfo(string name, int age)
//    {
//        Console.WriteLine($"Name: {name}");
//        Console.WriteLine($"Age: {age}");
//    }
//}
//---------------------------------------------------------------------
// Part 12: Testing Out Parameters in C#
// Write a C# program that defines a method called "GetSquareRoot" that calculates the square root of a number.
// Use an out parameter to return the square root of a given number.
// Hint: Define the method "GetSquareRoot" with an out parameter to store the result.
//class Program
//{
//    public static void Main()
//    {
//        Console.Write("Nhap mot so: ");
//        double number = double.Parse(Console.ReadLine());

//        GetSquareRoot(number, out double result);

//        Console.WriteLine($"Can bac hai cua {number} la: {result}");
//    }

//    static void GetSquareRoot(double number, out double squareRoot)
//    {
//        squareRoot = Math.Sqrt(number);
//    }
//}
//---------------------------------------------------------------------
// Part 13: Testing Default or Optional Parameters in C#
// Write a C# program that defines a method called "GreetUser" with two parameters: "name" and "greetingMessage".
// Set the default value of "greetingMessage" to "Hello".
// Call the "GreetUser" method with only the "name" parameter provided.
// Hint: Define the method "GreetUser" with a default value for one of its parameters.
class Program
{
    public static void Main()
    {
        GreetUser("John");
    }

    static void GreetUser(string name, string greetingMessage = "Hello")
    {
        Console.WriteLine($"{greetingMessage}, {name}!");
    }
}