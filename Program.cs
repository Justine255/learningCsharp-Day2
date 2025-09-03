using System;
namespace MyFirstProgram
{
  class Program
  {
    static void Main(string[] args)
    {
      string[] username = { "Justininiw00", "AdiSanti", "Saichii", "Shishui", "Tino" };
      string[] email = { "sedillo@gmail.com", "AdiSanti@gmail.com", "Saichii@gmail.com", "Shishui@gmail.com", "Tino@gmail.com" };
      string[] password = { "11100", "naffy", "seb", "pauline", "king" };

      Console.Write("Enter index: ");
      int index = Convert.ToInt32(Console.ReadLine());

      Console.WriteLine($"User {index} username is :{username[index]} ");
      Console.WriteLine($"User {index} email is    :{email[index]} ");
      Console.WriteLine($"User {index} password is :{password[index]} ");

    }
  }
}