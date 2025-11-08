using System;

namespace AttendanceCode
{					
public class Program
{
	public static void Main()
	{
		Console.Write("Please enter your first number: ");
		int firstNum = Convert.ToInt32(Console.ReadLine());
		Console.Write("Please enter the operator: ");
		char ope = Convert.ToChar(Console.ReadLine());
		Console.Write("Please enter your second number: ");
		int secondNum = Convert.ToInt32(Console.ReadLine());;

		if (ope == '+')
			{
				int result = firstNum + secondNum;
				Console.WriteLine($"The sum is: {result}");
			}
	
		else if (ope == '-')
			{
				int result = firstNum - secondNum;
				Console.WriteLine($"The difference is: {result}");		
			}
	
		else if (ope == '*')
			{
				int result = firstNum * secondNum;
				Console.WriteLine($"The product is: {result}");
			}
	
		else if (ope == '/')
			{
				int result = firstNum / secondNum;
				Console.WriteLine($"The quotient is: {result}");
			}
		else
			{
				Console.WriteLine("Error please try again");
			}
	
		}		
	}
}
