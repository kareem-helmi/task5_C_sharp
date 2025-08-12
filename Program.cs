using System;

namespace AllProblems
{
    class Program
    {
        static void Main()
        {
            //  PART 01 

            // Problem 1: Divide two integers with exception handling
            try
            {
                Console.WriteLine("Enter first integer:");
                int num1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter second integer:");
                int num2 = int.Parse(Console.ReadLine());

                int result = num1 / num2;
                Console.WriteLine($"Result: {result}");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: Cannot divide by zero.");
            }
            finally
            {
                Console.WriteLine("Operation complete");
            }
      

            // Problem 2: Accept only positive integers and Y > 1
            int X, Y;
            do
            {
                Console.WriteLine("Enter positive integer X:");
            } while (!int.TryParse(Console.ReadLine(), out X) || X <= 0);

            do
            {
                Console.WriteLine("Enter positive integer Y (> 1):");
            } while (!int.TryParse(Console.ReadLine(), out Y) || Y <= 1);
  

            // Problem 3: Nullable int with null-coalescing operator
            int? nullableInt = null;
            int defaultValue = nullableInt ?? 10; // Assign default if null
            Console.WriteLine($"Value with ?? operator: {defaultValue}");

            if (nullableInt.HasValue)
                Console.WriteLine($"HasValue: {nullableInt.Value}");
            else
                Console.WriteLine("Nullable has no value."); 

            // Problem 4: Array index out of bounds handling
            int[] arr1 = new int[5];
            try
            {
                int val = arr1[10];
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Error: Index out of range.");
            }
 

            // Problem 5: 3x3 array sum rows & columns
            int[,] matrix = new int[3, 3];
            Console.WriteLine("Enter 3x3 matrix values:");
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    matrix[i, j] = int.Parse(Console.ReadLine());

            for (int i = 0; i < 3; i++)
            {
                int rowSum = 0;
                for (int j = 0; j < 3; j++)
                    rowSum += matrix[i, j];
                Console.WriteLine($"Row {i} sum: {rowSum}");
            }
            for (int j = 0; j < 3; j++)
            {
                int colSum = 0;
                for (int i = 0; i < 3; i++)
                    colSum += matrix[i, j];
                Console.WriteLine($"Column {j} sum: {colSum}");
            }

            // Problem 6: Jagged array input/output
            int[][] jagged = new int[3][];
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter number of elements for row {i}:");
                int size = int.Parse(Console.ReadLine());
                jagged[i] = new int[size];
                for (int j = 0; j < size; j++)
                {
                    Console.WriteLine($"Enter element {j} for row {i}:");
                    jagged[i][j] = int.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("Jagged array values:");
            foreach (var row in jagged)
                Console.WriteLine(string.Join(" ", row));


            // Problem 7: Nullable reference types with null-forgiveness
            string? nullableStr = null;
            Console.WriteLine("Enter a string (or leave blank):");
            string input = Console.ReadLine();
            if (!string.IsNullOrEmpty(input))
                nullableStr = input;
            Console.WriteLine(nullableStr!);


            // Problem 8: Boxing and unboxing
            int num = 42;
            object boxed = num; // Boxing
            try
            {
                int unboxed = (int)boxed; // Unboxing
                Console.WriteLine($"Unboxed value: {unboxed}");
            }
            catch (InvalidCastException)
            {
                Console.WriteLine("Invalid cast during unboxing.");
            }
       

            // Problem 9: Method with out parameters
            SumAndMultiply(3, 4, out int sum, out int product);
            Console.WriteLine($"Sum: {sum}, Product: {product}");
      

            // Problem 10: Method with optional & named parameters
            PrintMessage("Hello");
            PrintMessage("Hi", 3);
            PrintMessage(times: 2, message: "Named params example");
      

            // Problem 11: Nullable array with null-propagation
            int[]? nullableArray = null;
            Console.WriteLine($"Array length: {nullableArray?.Length}");
            // Question: 

            // Problem 12: Switch expression for day of week
            Console.WriteLine("Enter a day of the week:");
            string day = Console.ReadLine();
            int dayNum = day.ToLower() switch
            {
                "monday" => 1,
                "tuesday" => 2,
                "wednesday" => 3,
                "thursday" => 4,
                "friday" => 5,
                "saturday" => 6,
                "sunday" => 7,
                _ => 0
            };
            Console.WriteLine($"Day number: {dayNum}");
 

            // Problem 13: SumArray with params
            Console.WriteLine($"Sum: {SumArray(1, 2, 3)}");
            Console.WriteLine($"Sum from array: {SumArray(new int[] { 4, 5, 6 })}");
     


            // PART 02 

            // Problem 1: Print numbers in a range
            Console.WriteLine("Enter a positive integer:");
            int limit = int.Parse(Console.ReadLine());
            for (int i = 1; i <= limit; i++)
                Console.Write(i + (i < limit ? ", " : "\n"));

            // Problem 2: Multiplication table up to 12
            Console.WriteLine("Enter a number for multiplication table:");
            int numTable = int.Parse(Console.ReadLine());
            for (int i = 1; i <= 12; i++)
                Console.WriteLine(numTable * i);

            // Problem 3: List even numbers
            Console.WriteLine("Enter a number to list even numbers:");
            int evenLimit = int.Parse(Console.ReadLine());
            for (int i = 2; i <= evenLimit; i += 2)
                Console.Write(i + (i < evenLimit ? ", " : "\n"));

            // Problem 4: Exponentiation
            Console.WriteLine("Enter base number:");
            int baseNum = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter exponent:");
            int exp = int.Parse(Console.ReadLine());
            int power = 1;
            for (int i = 0; i < exp; i++)
                power *= baseNum;
            Console.WriteLine($"Result: {power}");

            // Problem 5: Reverse string
            Console.WriteLine("Enter a string to reverse:");
            string strToReverse = Console.ReadLine();
            char[] charArray = strToReverse.ToCharArray();
            Array.Reverse(charArray);
            Console.WriteLine(new string(charArray));

            // Problem 6: Reverse integer
            Console.WriteLine("Enter an integer to reverse:");
            string intStr = Console.ReadLine();
            char[] intChars = intStr.ToCharArray();
            Array.Reverse(intChars);
            Console.WriteLine(new string(intChars));

            // Problem 7: Longest distance between matching elements
            Console.WriteLine("Enter array size:");
            int n = int.Parse(Console.ReadLine());
            int[] arrInput = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Enter element {i}:");
                arrInput[i] = int.Parse(Console.ReadLine());
            }
            int maxDist = 0;
            for (int i = 0; i < n; i++)
                for (int j = i + 1; j < n; j++)
                    if (arrInput[i] == arrInput[j])
                        maxDist = Math.Max(maxDist, j - i - 1);
            Console.WriteLine($"Longest distance: {maxDist}");

            // Problem 8: Reverse words in a sentence
            Console.WriteLine("Enter a sentence:");
            string sentence = Console.ReadLine();
            string[] words = sentence.Split(' ');
            Array.Reverse(words);
            Console.WriteLine(string.Join(" ", words));
        }

        static void SumAndMultiply(int a, int b, out int sum, out int product)
        {
            sum = a + b;
            product = a * b;
        }

        static void PrintMessage(string message, int times = 5)
        {
            for (int i = 0; i < times; i++)
                Console.WriteLine(message);
        }

        static int SumArray(params int[] numbers)
        {
            int total = 0;
            foreach (int num in numbers)
                total += num;
            return total;
        }
    }
}
