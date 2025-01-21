using System;

namespace STM32_UART_Command_Parser.Commands
{
    class CommandPrint : ICommand
    {
        string _message;

        public CommandPrint(string message = null)
        {
            _message = message;
        }
        public void Execute(string data = null)
        {
            if (_message == null)
            {
                Console.WriteLine(data);
            }
            else
            {
                Console.WriteLine(_message);
            }
        }
    }
}