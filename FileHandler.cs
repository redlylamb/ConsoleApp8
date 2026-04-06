using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    public class FileHandler : EventHandlerBase
    {
        private string _path = "log.txt";

        public FileHandler(IFormatStrategy strategy) : base(strategy) { }

        protected override void SendMessage(string message)
        {
            File.AppendAllText(_path, message + "\n");
        }
    }
}
