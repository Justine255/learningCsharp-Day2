using System;
namespace MyFirstProgram
{
  class Program
  {
    static void Main(string[] args)
    {

      string greet = "Correct! Well done,";

      Console.Write("Enter your name: ");
      string name = Convert.ToString(Console.ReadLine());

      Console.Write("Enter the first number: ");
      float firstNum = Convert.ToSingle(Console.ReadLine());

      Console.Write("Enter the second number: ");
      float secondNum = Convert.ToSingle(Console.ReadLine());

      Console.WriteLine("");
      Console.WriteLine("---------------------------------");
      Console.WriteLine("");

      float sum = firstNum + secondNum;
      float diff = firstNum - secondNum;
      float product = firstNum * secondNum;
      float quotient = firstNum / secondNum;
      float remainder = firstNum % secondNum;

      Console.WriteLine("---------------------------------");

      Console.WriteLine($"The sum is {sum}");
      Console.WriteLine($"The difference is {diff}");
      Console.WriteLine($"The product is {product}");
      Console.WriteLine($"The quotient is {quotient}");
      Console.WriteLine($"The remainder is {remainder}");

      Console.WriteLine("---------------------------------");

      Console.WriteLine("Choose Operation: A / S / M / D / R");

      char ope = Convert.ToChar(Console.ReadLine());

      if (ope == 'A')
      {
        Console.WriteLine($"Quick Question: What is {firstNum} + {secondNum} ?");
        float ans = Convert.ToSingle(Console.ReadLine());
        if (ans == sum)
        {
          Console.WriteLine($"Your answer: {ans}");
          Console.WriteLine($"{greet}{name}!");
        }
        else
        {
          Console.WriteLine("You're wrong but nice try!");
        }
      }
      else if (ope == 'S')
      {
        Console.WriteLine($"Quick Question: What is {firstNum} - {secondNum}?");
        float ans = Convert.ToSingle(Console.ReadLine());
        if (ans == diff)
        {
          Console.WriteLine($"Your answer: {ans}");
          Console.WriteLine($"{greet}{name}!");
        }
        else
        {
          Console.WriteLine("You're wrong but nice try!");
        }
      }
      else if (ope == 'M')
      {
        Console.WriteLine($"Quick Question: What is {firstNum} * {secondNum}?");
        float ans = Convert.ToSingle(Console.ReadLine());
        if (ans == product)
        {
          Console.WriteLine($"Your answer: {ans}");
          Console.WriteLine($"{greet}{name}!");
        }
        else
        {
          Console.WriteLine("You're wrong but nice try!");
        }
      }
      else if (ope == 'D')
      {
        Console.WriteLine($"Quick Question: What is {firstNum} / {secondNum}?");
        float ans = Convert.ToSingle(Console.ReadLine());
        if (ans == quotient)
        {
          Console.WriteLine($"Your answer: {ans}");
          Console.WriteLine($"{greet} + {name}!");
        }
        else
        {
          Console.WriteLine("You're wrong but nice try!");
        }
      }
      else if (ope == 'R')
      {
        Console.WriteLine($"Quick Question: What is {firstNum} % {secondNum}?");
        float ans = Convert.ToSingle(Console.ReadLine());
        if (ans == remainder)
        {
          Console.WriteLine($"Your answer: {ans}");
          Console.WriteLine($"{greet}{name}!");
        }
        else
        {
          Console.WriteLine("You're wrong but nice try!");
        }
      }
      else
      {
        Console.WriteLine("Invalid Operation");
      }
    }
  }
}