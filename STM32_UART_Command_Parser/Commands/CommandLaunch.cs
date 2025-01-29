using System;
using System.Diagnostics;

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
            
            //Process.Start(Args?[0]);

            var temp = Args?[0];
            //Console.WriteLine(temp);

            try
            {
                _ = Process.Start(new ProcessStartInfo("cmd", $" /C \"{temp}\" ") // cmd /C "exePath args"
                {
                    UseShellExecute = false,
                    RedirectStandardError = true,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                });
            }
            catch (Exception)
            {
                Console.WriteLine($"Failed to execute Launch command: {temp}");
            }
        }
    }
}
