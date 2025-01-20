using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Management;
using System.Text.RegularExpressions;
using System.Threading;

namespace STM32_UART_Parser
{
    class Program
    {
        static string deviceHardwareID = @"FTDIBUS\COMPORT&VID_0403&PID_6001";
        static string devicePortName;
        static SerialPort serialDevice = null;
        static int connectionInterval = 5000;
        static bool isConnected = false;

        static void Main(string[] args)
        {
            //var foo = new SerialConnection();

            Console.WriteLine("[STM32 UART Parser]\nPress any key to exit...\n\n");

            var timer = new Timer(ConnectionWatchdog, null, 0, connectionInterval);

            Console.ReadKey();
            timer.Dispose();
            DeviceCleanup();
        }

        private static void DeviceCleanup()
        {
            Debug.WriteLine("Device Cleanup");
            if (serialDevice != null)
            {
                try
                {
                    serialDevice.DataReceived -= SerialDevice_DataReceived;
                    Thread.Sleep(1000);
                    serialDevice?.Dispose();
                    Thread.Sleep(500);
                    serialDevice?.Close();
                    serialDevice = null;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error closing the serial device. {ex.Message}");
                }
            }
        }

        private static void ConnectionWatchdog(object state)
        {
            if (serialDevice == null || !serialDevice.IsOpen) //If not connected to COM port
            {
                if (isConnected)
                {
                    isConnected = false;
                    Console.WriteLine($"[{devicePortName}] DISCONNECTED...\n\n");
                }
                if (FindDevice()) ConnectToDevice(); //Find and connect to COM port
            }
        }

        private static bool FindDevice()
        {
            bool isFound = false;

            var searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT Name,HardwareID FROM Win32_PnPEntity");

            try
            {
                foreach (ManagementBaseObject entity in searcher.Get())
                {
                    if (entity.GetPropertyValue("HardwareID") is string[] hardwareID)
                    {
                        if (hardwareID.Contains(deviceHardwareID))
                        {
                            var name = entity.GetPropertyValue("Name").ToString(); // Name such as 'USB Serial Port (COM18)'

                            var r = new Regex(@"(COM\d+)(?!\()"); // Find COM port number
                            devicePortName = r.Match(name).Value;

                            isFound = true;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error finding device: {ex.Message}");
                DeviceCleanup();
            }

            return isFound;
        }

        private static void ConnectToDevice()
        {
            try
            {
                serialDevice = new SerialPort(devicePortName, 9600, Parity.None, 8, StopBits.One);
                serialDevice.DataReceived += SerialDevice_DataReceived;
                serialDevice.ErrorReceived += SerialDevice_ErrorReceived;
                serialDevice.Open();
                Console.WriteLine($"[{devicePortName}] CONNECTED...");
                isConnected = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to connect to serial device: {ex.Message}");
                DeviceCleanup();
            }
        }

        private static void SerialDevice_ErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            Console.WriteLine($"Serial Error Received: {e.EventType}");
        }

        private static void SerialDevice_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                var serialPort = sender as SerialPort;
                Console.WriteLine(serialPort.ReadLine());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error receiving serial data: {ex.Message}");
                DeviceCleanup();
            }
        }
    }
}
