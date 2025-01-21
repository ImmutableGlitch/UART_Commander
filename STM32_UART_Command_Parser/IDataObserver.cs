using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM32_UART_Command_Parser
{
    public interface IDataObserver
    {
        void OnDataReceived(string data);
    }
}
