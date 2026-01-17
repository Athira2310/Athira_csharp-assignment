using System;

class Program
{
	static void Main()
	{
		int choice;

		Console.WriteLine("----- MENU -----");
		Console.WriteLine("1. Even or Odd");
		Console.WriteLine("2. Prime Number");
		Console.WriteLine("3. Palindrome");
		Console.WriteLine("4. Fibonacci Series");
		Console.WriteLine("5. Factorial");
		Console.WriteLine("6. Reverse Number");
		Console.Write("Enter your choice: ");
		choice = Convert.ToInt32(Console.ReadLine());

		switch (choice)
		{
			case 1: // Even or Odd
				Console.Write("Enter a number: ");
				int n1 = Convert.ToInt32(Console.ReadLine());
				if (n1 % 2 == 0)
					Console.WriteLine("Even Number");
				else
					Console.WriteLine("Odd Number");
				break;

			case 2: // Prime Number
				Console.Write("Enter a number: ");
				int n2 = Convert.ToInt32(Console.ReadLine());
				bool isPrime = true;

				if (n2 <= 1)
					isPrime = false;

				for (int i = 2; i <= n2 / 2; i++)
				{
					if (n2 % i == 0)
					{
						isPrime = false;
						break;
					}
				}

				Console.WriteLine(isPrime ? "Prime Number" : "Not a Prime Number");
				break;

			case 3: // Palindrome
				Console.Write("Enter a number: ");
				int n3 = Convert.ToInt32(Console.ReadLine());
				int temp = n3, rev = 0;

				while (n3 != 0)
				{
					rev = rev * 10 + n3 % 10;
					n3 /= 10;
				}

				Console.WriteLine(temp == rev ? "Palindrome Number" : "Not a Palindrome");
				break;

			case 4: // Fibonacci
				Console.Write("Enter limit: ");
				int limit = Convert.ToInt32(Console.ReadLine());
				int a = 0, b = 1, c;

				Console.Write("Fibonacci Series: ");
				for (int i = 1; i <= limit; i++)
				{
					Console.Write(a + " ");
					c = a + b;
					a = b;
					b = c;
				}
				Console.WriteLine();
				break;

			case 5: // Factorial
				Console.Write("Enter a number: ");
				int n5 = Convert.ToInt32(Console.ReadLine());
				int fact = 1;

				for (int i = 1; i <= n5; i++)
				{
					fact *= i;
				}

				Console.WriteLine("Factorial = " + fact);
				break;

			case 6: // Reverse
				Console.Write("Enter a number: ");
				int n6 = Convert.ToInt32(Console.ReadLine());
				int reverse = 0;

				while (n6 != 0)
				{
					reverse = reverse * 10 + n6 % 10;
					n6 /= 10;
				}

				Console.WriteLine("Reverse = " + reverse);
				break;

			default:
				Console.WriteLine("Invalid Choice");
				break;
		}
	}
}
