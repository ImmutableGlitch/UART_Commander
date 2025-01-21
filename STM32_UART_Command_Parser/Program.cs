using System;
using System.Threading;

namespace STM32_UART_Command_Parser
{
    class Program
    {
        static int connectionInterval = 5000;
        static SerialDevice serialDevice = SerialDevice.Instance;

        static void Main(string[] args)
        {
            Console.WriteLine("[STM32 UART Parser]\nPress any key to exit...\n\n");

            var timer = new Timer(ConnectionWatchdog, null, 0, connectionInterval);

            Console.ReadKey();
            timer.Dispose();
            serialDevice.DeviceCleanup();
        }

        private static void ConnectionWatchdog(object state)
        {
            if (serialDevice.Port == null || !serialDevice.Port.IsOpen) //If not connected to COM port
            {
                serialDevice.IsConnected = false;
                if (serialDevice.FindDevice()) serialDevice.ConnectToDevice(); //Find and connect to COM port
            }
        }

    }
}
