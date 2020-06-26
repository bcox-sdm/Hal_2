using Essentium3D.Agito.Argus.Dictionaries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Argus
{
    class Program
    {
        static void Main(string[] args)
        {
            
            while (true)
            {
                Console.WriteLine("Command to Execute:");
                string command = readLineWithCancel();
                processCommand(command);
            }
        }

        private static void processCommand(string command)
        {
            if (command == null)
            {
                command = "ABORT";
            }
            string simpleCommand = command.Split(' ')[0];
            List<string> parameters = command.Split(' ').ToList();
            parameters.RemoveAt(0);
            Command commandObj = Commands.CommandList.Where(c => c.CommandString.ToUpper() == simpleCommand.ToUpper()).FirstOrDefault();
            if (commandObj == null)
            {
                Console.WriteLine("Invalid Command please review it.");
            }
            else
            {
                Console.WriteLine();
                try
                {
                    commandObj.Process.Invoke(parameters);
                    Console.WriteLine("Send to execute Command");
                }
                catch
                {
                    Console.WriteLine("Error Executing the Command");
                }

            }
        }

        //Returns null if ESC key pressed during input.
        private static string readLineWithCancel()
        {
            string result = null;

            StringBuilder buffer = new StringBuilder();

            //The key is read passing true for the intercept argument to prevent
            //any characters from displaying when the Escape key is pressed.
            ConsoleKeyInfo info = Console.ReadKey(true);
            while (info.Key != ConsoleKey.Enter && info.Key != ConsoleKey.Escape)
            {
                //breaking keys
                if (info.Key == ConsoleKey.F12) {
                    return "Halt";
                }


                    Console.Write(info.KeyChar);
                if (info.Key != ConsoleKey.Backspace)
                {
                    buffer.Append(info.KeyChar);
                }
                else
                {
                    if (buffer.Length > 0)
                    {
                        buffer.Remove(buffer.Length - 1, 1);
                    }
                }
                info = Console.ReadKey(true);

                
            }

            if (info.Key == ConsoleKey.Enter)
            {
                result = buffer.ToString();
            }

            return result;
        }
    }
}
