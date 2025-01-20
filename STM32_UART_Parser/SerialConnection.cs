using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM32_UART_Parser
{
    public class SerialConnection
    {
        private static SerialConnection m_instance;

        private SerialConnection() { }

        public static SerialConnection Instance
        {
            get
            {
                if (m_instance == null)
                {
                    m_instance = new SerialConnection();
                }
                return m_instance;
            }
        }

        public static string Hello()
        {
            return "hi there";
        }

        public static void Red(object state)
        {

        }

        public static void Blue(object state)
        {

        }
    }
}
