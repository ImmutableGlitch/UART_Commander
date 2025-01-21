using System;
using System.Windows.Forms;

namespace STM32_UART_Command_Parser.Commands
{
    class CommandMsgBox : ICommand
    {
        public void Execute(string data = null)
        {
            MessageBox.Show(data);
        }
    }
}