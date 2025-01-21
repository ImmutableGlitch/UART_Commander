using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM32_UART_Command_Parser.Commands
{
    class CommandLaunch : ICommand
    {
        public string[] Args;

        public CommandLaunch(params string[] args)
        {
            Args = args;
        }

        public void Execute(string data = null)
        {
            //if (Arguments.Length > 0)
            //{
                //TODO: maybe use ProcessStartInfo for multiple args
            //}
            Process.Start(Args?[0]);
        }
    }
}
