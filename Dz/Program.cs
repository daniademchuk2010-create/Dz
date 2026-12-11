namespac
namespace Dz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Main1();
            Main2();
            Main3();
            Main4();
            Main5();
            Main6();
        }

        // ЗАВДАННЯ 1
        static void Main1()
        {
            Console.WriteLine("It's easy to win forgiveness for being wrong;");
            Console.WriteLine("being right is what gets you into real trouble.");
            Console.WriteLine("Bjarne Stroustrup");
        }

        // ЗАВДАННЯ 2
        static void Main2()
        {
            Console.WriteLine("Enter a first number:");
            int firstNumber = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter a second number:");
            int secondNumber = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter a third number:");
            int thirdNumber = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter a fourth number:");
            int fourthNumber = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter a fifth number:");
            int fifthNumber = int.Parse(Console.ReadLine());

            Console.WriteLine("Sum: " + (firstNumber + secondNumber + thirdNumber + fourthNumber + fifthNumber));

            Console.WriteLine("Product: " + ((long)firstNumber * secondNumber * thirdNumber * fourthNumber * fifthNumber));

            Console.WriteLine("Minimal number: " +
                Math.Min(Math.Min(Math.Min(firstNumber, secondNumber),
                Math.Min(thirdNumber, fourthNumber)), fifthNumber));

            Console.WriteLine("Maximal number: " +
                Math.Max(Math.Max(Math.Max(firstNumber, secondNumber),
                Math.Max(thirdNumber, fourthNumber)), fifthNumber));
        }

        // ЗАВДАННЯ 3
        static void Main3()
        {
            int number, reversed = 0;

            Console.WriteLine("Enter a six-digit number:");
            number = int.Parse(Console.ReadLine());

            for (int i = 0; i < 6; i++)
            {
                int digit = number % 10;
                reversed = reversed * 10 + digit;
                number /= 10;
            }

            Console.WriteLine("Reversed number: " + reversed);
        }

        // ЗАВДАННЯ 4
        static void Main4()
        {
            Console.WriteLine("Enter the beginning of the range:");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the end of the range:");
            int b = int.Parse(Console.ReadLine());

            int first = 0;
            int second = 1;

            while (first <= b)
            {
                if (first >= a)
                {
                    Console.Write(first + " ");
                }

                int next = first + second;
                first = second;
                second = next;
            }

            Console.WriteLine();
        }

        // ЗАВДАННЯ 5
        static void Main5()
        {
            Console.WriteLine("Enter A:");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter B:");
            int b = int.Parse(Console.ReadLine());

            for (int i = a; i <= b; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write(i + " ");
                }

                Console.WriteLine();
            }
        }

        // ЗАВДАННЯ 6
        static void Main6()
        {
            Console.WriteLine("Enter line length:");
            int length = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter fill symbol:");
            char symbol = char.Parse(Console.ReadLine());

            Console.WriteLine("Enter direction (1 - horizontal, 2 - vertical):");
            int direction = int.Parse(Console.ReadLine());

            for (int i = 0; i < length; i++)
            {
                Console.Write(symbol);

                if (direction == 2)
                {
                    Console.WriteLine();
                }
            }

            if (direction == 1)
            {
                Console.WriteLine();
            }
        }
    }
}
