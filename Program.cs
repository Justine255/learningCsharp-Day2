using System;
namespace MyFirstProgram
{
  class Program
  {
    static void Main(string[] args)
    {



      Console.Write("Enter a month: ");
      int month = Convert.ToInt32(Console.ReadLine());

      Console.Write("Enter a day  : ");
      int day = Convert.ToInt32(Console.ReadLine());

      Console.Write("Enter a year : ");
      int year = Convert.ToInt32(Console.ReadLine());

      if (day > 31)
      {
        Console.Write("There's no month higher than 31");
      }
      else
      {
        switch (month)
        {
          case 1:
            Console.Write("January " + day + ", " + year);
            break;
          case 2:
            Console.Write("February " + day + ", " + year);
            break;
          case 3:
            Console.Write("March " + day + ", " + year);
            break;
          case 4:
            Console.Write("April " + day + ", " + year);
            break;
          case 5:
            Console.Write("May " + day + ", " + year);
            break;
          case 6:
            Console.Write("June " + day + ", " + year);
            break;
          case 7:
            Console.Write("July " + day + ", " + year);
            break;
          case 8:
            Console.Write("August " + day + ", " + year);
            break;
          case 9:
            Console.Write("September " + day + ", " + year);
            break;
          case 10:
            Console.Write("October " + day + ", " + year);
            break;
          case 11:
            Console.Write("November " + day + ", " + year);
            break;
          case 12:
            Console.Write("December " + day + ", " + year);
            break;
          default:
            Console.Write("Month higher than 12 is invalid");
            break;
        }
      }






    }
  }
}