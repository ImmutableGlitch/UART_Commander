using System.Collections.Generic;
using STM32_UART_Command_Parser.Commands;

namespace STM32_UART_Command_Parser.Profiles
{
    public abstract class BaseProfile : IDataObserver
    {
        protected ICommand _command;

        public string Name { get; }

        public Dictionary<string, ICommand> CommandMapping;

        protected BaseProfile(string name) => Name = name;

        public abstract void OnDataReceived(string data);

        protected virtual void ProcessCommand(string data)
        {
            if (CommandMapping != null)
            {
                if (CommandMapping.TryGetValue(data, out _command))
                {
                    _command.Execute(data);
                }
            }
        }
    }
}
