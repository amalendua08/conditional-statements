using System;
namespace conditional
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* #if statement:
              int x = 5;
              if (x > 0)
              {
                  Console.WriteLine(x + " is a positive number");

          }   #if else statement:
              int y = -1;
              if (y > 0)
              {
                  Console.WriteLine(y + " is a positive number");
              }
              else
              {
                  Console.WriteLine(y + " is a negative number");
              }
            #if else if statement:
            int x = -2;
            if (x > 0)
            {
                Console.WriteLine(x + " is a positive number");
            }
            else if (x == 0)
            {
                Console.WriteLine("The number is zero");
            }
            else
            {
                Console.WriteLine(x + " is a negative number");
            }
            # Ternary Operator:
            int x = -1;
            string y=(x>0)? $"{x} is a positive number": $"{x} is a negative number";
            Console.WriteLine(y);
            */


            string userRole = "Guest";
            switch (userRole)
            {
                case "Admin":
                    Console.WriteLine("You have full access.");
                    break;
                case "Editor":
                    Console.WriteLine("You can edit content.");
                    break;
                case "Viewer":
                    Console.WriteLine("you can view content.");
                    break;
                case "Guest":
                    Console.WriteLine("You have Limited access.");
                    break;
                default:
                    Console.WriteLine("Invalid role.");
                    break;
            }

        }
    }
}
