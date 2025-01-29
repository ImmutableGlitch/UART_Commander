using System;
using System.Threading;
using STM32_UART_Command_Parser.Profiles;

namespace STM32_UART_Command_Parser
{
    class Program
    {
        static int connectionInterval = 10000;
        static SerialDevice serialDevice = SerialDevice.Instance;

        static void Main(string[] args)
        {
            Console.WriteLine("[STM32 UART Parser]\nPress any key to exit...\n\n");

            var pm = new ProfileManager();
            pm.LoadProfiles();
            //pm.SwitchProfile(pm.ProfileList[2]);

            serialDevice.RegisterObserver(pm);

            var timer = new Timer(ConnectionWatchdog, null, 0, connectionInterval);

            // TODO: provide profile switching with stdin
            Console.ReadKey();
            timer.Dispose();
            serialDevice.Stop();
        }

        private static void ConnectionWatchdog(object state) => serialDevice.Start();

    }
}
