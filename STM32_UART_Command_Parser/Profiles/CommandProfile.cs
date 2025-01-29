namespace STM32_UART_Command_Parser.Profiles
{
    class CommandProfile : BaseProfile
    {
        public CommandProfile(string name) : base(name) { }

        public override void OnDataReceived(string data)
        {
            //TODO: launch this in new task
            ProcessCommand(data);
        }
    }
}
