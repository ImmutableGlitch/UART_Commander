using System;
using System.Collections.Generic;
using STM32_UART_Command_Parser.Commands;

namespace STM32_UART_Command_Parser.Profiles
{
    class DataLoggerProfile : BaseProfile
    {
        public override Dictionary<string, ICommand> CommandMapping { get; set; }

        public DataLoggerProfile(){}

        public override void OnDataReceived(string data)
        {
            Console.WriteLine($"[DataLogger]  ({DateTime.Now}) : {data}"); //Use DateTime.Now:T to show time only
        }
    }
}
