using System;
using System.Windows.Forms;

namespace STM32_UART_Command_Parser.Commands
{
    class CommandMsgBox : ICommand
    {
        string _message;

        public CommandMsgBox(string message = null)
        {
            _message = message;
        }

        public void Execute(string data = null)
        {
            if (_message == null) MessageBox.Show(data);
            else MessageBox.Show(_message);
        }
    }
}