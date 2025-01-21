using System.Collections.Generic;
using STM32_UART_Command_Parser.Commands;

namespace STM32_UART_Command_Parser.Profiles
{
    public abstract class BaseProfile : IDataObserver
    {
        private ICommand _command;

        //TODO: use constructor to populate the mapping by reading from config file
        public abstract Dictionary<string, ICommand> CommandMapping { get; set; }

        public virtual void OnDataReceived(string data)
        {
            //TODO: launch this in new task
            ProcessCommand(data);
        }

        protected virtual void ProcessCommand(string data)
        {
            if (CommandMapping.TryGetValue(data, out _command))
            {
                _command.Execute(data);
            }
        }
    }
}
