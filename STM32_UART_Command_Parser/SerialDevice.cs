using System;
using System.Linq;
using System.Threading;
using System.IO.Ports;
using System.Management;
using System.Text.RegularExpressions;

namespace STM32_UART_Command_Parser
{
    public class SerialDevice
    {
        static string _deviceHardwareID = @"FTDIBUS\COMPORT&VID_0403&PID_6001";
        static string _devicePortName;
        static bool _isConnected = false;
        static SerialPort _serialPort = null;
        static SerialDevice _instance;

        private SerialDevice() { }


        public static SerialDevice Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SerialDevice();
                }
                return _instance;
            }
        }

        public SerialPort Port
        {
            get => _serialPort;
        }

        public bool IsConnected
        {
            get => _isConnected;
            set
            {
                if (value == false && _isConnected) // if no longer connected
                {
                    Console.WriteLine($"[{_devicePortName}] DISCONNECTED...\n\n");
                }
                _isConnected = value;
            }
        }

        public bool FindDevice()
        {
            bool isFound = false;

            var searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT Name,HardwareID FROM Win32_PnPEntity");

            try
            {
                foreach (ManagementBaseObject entity in searcher.Get())
                {
                    if (entity.GetPropertyValue("HardwareID") is string[] hardwareID)
                    {
                        if (hardwareID.Contains(_deviceHardwareID))
                        {
                            var name = entity.GetPropertyValue("Name").ToString(); // Name such as 'USB Serial Port (COM18)'

                            var r = new Regex(@"(COM\d+)(?!\()"); // Find COM port number
                            _devicePortName = r.Match(name).Value;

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

        public void ConnectToDevice()
        {
            try
            {
                _serialPort = new SerialPort(_devicePortName, 9600, Parity.None, 8, StopBits.One);
                _serialPort.DataReceived += SerialDevice_DataReceived;
                _serialPort.ErrorReceived += SerialDevice_ErrorReceived;
                _serialPort.Open();
                Console.WriteLine($"[{_devicePortName}] CONNECTED...");
                IsConnected = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to connect to serial device: {ex.Message}");
                DeviceCleanup();
            }
        }

        public void SerialDevice_ErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            Console.WriteLine($"Serial Error Received: {e.EventType}");
        }

        public void SerialDevice_DataReceived(object sender, SerialDataReceivedEventArgs e)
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

        public void DeviceCleanup()
        {
            if (_serialPort != null)
            {
                try
                {
                    _serialPort.DataReceived -= SerialDevice_DataReceived;
                    Thread.Sleep(1000);
                    _serialPort?.Dispose();
                    Thread.Sleep(500);
                    _serialPort?.Close();
                    _serialPort = null;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error closing the serial device. {ex.Message}");
                }
            }
        }
    }
}
