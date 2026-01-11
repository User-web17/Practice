using System;
using System.Collections.Generic;
using System.Text;

namespace Practice.Patterns.Singleton
{
    public class Logger
    {
        public static Logger Instance = new Logger();
        private Logger() { }

        public void Log(string message)
        {
            DateTime now = DateTime.Now;
            Console.WriteLine($"[{now.ToString()}] {message}");
        }

        public Logger GetLogger()
        {
            return Instance;
        }
    }
}
