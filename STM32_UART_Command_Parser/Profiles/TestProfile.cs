using System.Collections.Generic;
using STM32_UART_Command_Parser.Commands;

namespace STM32_UART_Command_Parser.Profiles
{
    class TestProfile : BaseProfile
    {
        public TestProfile(string name) : base(name)
        {
            CommandMapping = new Dictionary<string, ICommand>();

            CommandMapping.Add("1_toggled", new CommandLaunch("notepad.exe"));
            CommandMapping.Add("2_toggled", new CommandLaunch("calc.exe"));
            CommandMapping.Add("3_toggled", new CommandLaunch("mspaint.exe"));
            CommandMapping.Add("4_toggled", new CommandLaunch("explorer.exe"));
            CommandMapping.Add("5_toggled", new CommandPrint());
            CommandMapping.Add("6_toggled", new CommandPrint());
            CommandMapping.Add("7_toggled", new CommandPrint());
            CommandMapping.Add("8_toggled", new CommandPrint());
            CommandMapping.Add("9_toggled", new CommandPrint());
            CommandMapping.Add("0_toggled", new CommandPrint());
            CommandMapping.Add("Action1_toggled", new CommandPrint("Hello World!"));
            CommandMapping.Add("Action2_toggled", new CommandMsgBox());
        }

        public override void OnDataReceived(string data)
        {
            ProcessCommand(data);
        }
    }
}
