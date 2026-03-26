using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PseudoOSCons.Resources
{
    public static class Styles
    {
        public static void NormalText(string text)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("Fab ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("|| " + text);
        }

        public static void Error(string text)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("[X] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("|| " + text);
        }

        public static void Info(string text)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("[i] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("|| " + text);
        }

        public static void PlayStartup()
        {
            Console.Beep(200, 300);
            Console.Beep(400, 100);
            Console.Beep(600, 100);
            Console.Beep(800, 100);
        }
    }
}
