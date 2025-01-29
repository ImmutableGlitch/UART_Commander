using System;
using System.Linq;
using System.Threading;
using System.IO.Ports;
using System.Management;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace STM32_UART_Command_Parser
{
    public class SerialDevice
    {
        static string _deviceHardwareID = @"FTDIBUS\COMPORT&VID_0403&PID_6001";
        static string _devicePortName;
        static SerialPort _serialPort = null;
        static SerialDevice _instance;
        private List<IDataObserver> _observers;

        private SerialDevice()
        {
            _observers = new List<IDataObserver>();
        }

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
            get => _serialPort != null && _serialPort.IsOpen;
        }

        /// <summary>
        /// Start connection with serial port
        /// </summary>
        public void Start()
        {
            if (!IsConnected)
            {
                if (FindDevice())
                {
                    ConnectToDevice();
                }
            }
        }

        /// <summary>
        /// Stop connection with serial port
        /// </summary>
        public void Stop()
        {
            if (_serialPort != null)
            {
                try
                {
                    _serialPort.DataReceived -= SerialDevice_DataReceived;
                    _serialPort?.Close(); //closes and disposes
                    Thread.Sleep(1000);
                    _serialPort = null;
                    Console.WriteLine($"[{_devicePortName}] DISCONNECTED...\n\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error closing the serial device. {ex.Message}");
                }
            }
        }

        public void RegisterObserver(IDataObserver observer) => _observers?.Add(observer);

        public void UnregisterObserver(IDataObserver observer) => _observers?.Remove(observer);

        private void NotifyObservers(string data)
        {
            if (_observers.Count > 0)
            {
                foreach (var observer in _observers)
                {
                    observer?.OnDataReceived(data);
                }
            }
            else
            {
                Console.WriteLine($"[SerialDevice] Data Received: {data}");
            }
        }

        private bool FindDevice()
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
                Stop();
            }

            return isFound;
        }

        private void ConnectToDevice()
        {
            try
            {
                _serialPort = new SerialPort(_devicePortName, 9600, Parity.None, 8, StopBits.One);
                _serialPort.DataReceived += SerialDevice_DataReceived;
                _serialPort.ErrorReceived += SerialDevice_ErrorReceived;
                _serialPort.Open();
                Console.WriteLine($"[{_devicePortName}] CONNECTED...\n\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to connect to serial device: {ex.Message}");
                Stop();
            }
        }

        private void SerialDevice_ErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            Console.WriteLine($"Serial Error Received: {e.EventType}");
        }

        private void SerialDevice_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                var serialPort = sender as SerialPort;
                string data = serialPort.ReadLine();
                NotifyObservers(data.Trim());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error receiving serial data: {ex.Message}");
                Stop();
            }
        }

    }
}
