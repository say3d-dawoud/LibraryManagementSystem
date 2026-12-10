using System;
using System.Collections.Generic;
using System.Text;

namespace Library_project.ConsoleApp
{
    internal static class Input
    {
        public static int ReadInt(string message)
        {
            int IntInput;

            while (true)
            {

                Console.WriteLine(message);
                string? input = Console.ReadLine();
                if (input == null)
                {


                    throw new InvalidOperationException("The input can't be null");
                }
                if (int.TryParse(input, out IntInput)) { return IntInput; }
                else
                {
                    Console.WriteLine("Invalid option, Please enter a number");
                }

            }
        }

        public static char ReadYesNo(string message)
        {
            char charInput;
            while (true)
            {
                Console.WriteLine(message);
                string? input = Console.ReadLine();
                if(input == null)  throw new InvalidOperationException("The input can't be null");
                if (char.TryParse(input.ToLower(), out charInput) && (charInput == 'y' || charInput == 'n'))
                {
                    return charInput;
   

                    
                }
                else{ Console.WriteLine("The input must be y or n"); }

            }
        }
        
    }
}
