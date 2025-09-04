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

      string monthWord;

      if (day > 31)
      {
        Console.Write("There's no month higher than 31");
      }
      else
      {
        switch (month)
        {
          case 1:
            monthWord = "January";
            break;
          case 2:
            monthWord = "February";
            break;
          case 3:
            monthWord = "March";
            break;
          case 4:
            monthWord = "April";
            break;
          case 5:
            monthWord = "May";
            break;
          case 6:
            monthWord = "June";
            break;
          case 7:
            monthWord = "July";
            break;
          case 8:
            monthWord = "August";
            break;
          case 9:
            monthWord = "September";
            break;
          case 10:
            monthWord = "October";
            break;
          case 11:
            monthWord = "November";
            break;
          case 12:
            monthWord = "December";
            break;
          default:
            monthWord = "";
            Console.Write("Month higher than 12 is invalid");
            break;
        }
        if (monthWord != "")
        {
          Console.WriteLine(monthWord + " " + day + ", " + year);
        }
        if (month == 2 && day > 28)
        {
          Console.WriteLine("February can't be higher at 28 unless it's leap year.");
        }
      }






    }
  }
}