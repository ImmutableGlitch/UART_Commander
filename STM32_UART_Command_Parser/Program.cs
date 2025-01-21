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

            //BaseProfile profile = new BtnMatrixProfile();
            BaseProfile profile = new DataLoggerProfile();
            serialDevice.RegisterObserver(profile);

            var timer = new Timer(ConnectionWatchdog, null, 0, connectionInterval);

            Console.ReadKey();
            timer.Dispose();
            serialDevice.Stop();
        }

        private static void ConnectionWatchdog(object state) => serialDevice.Start();

    }
}
