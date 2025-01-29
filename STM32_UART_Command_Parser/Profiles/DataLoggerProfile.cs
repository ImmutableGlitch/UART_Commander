using System;
using STM32_UART_Command_Parser.Commands;

namespace STM32_UART_Command_Parser.Profiles
{
    class DataLoggerProfile : BaseProfile
    {
        public DataLoggerProfile(string name) : base(name) 
        {
            _command = new CommandPrint();
        }

        public override void OnDataReceived(string data)
        {
            _command.Execute($"[DataLogger]  ({DateTime.Now}) : {data}"); //Use DateTime.Now:T to show time only
        }
    }
}
