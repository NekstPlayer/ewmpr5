using System;
using System.Xml.Linq;

namespace Pr5
{
    public class Thermostat : Device
    {
        private int _temperature;

        public Thermostat(string id = "THERMO001")
        {
            DeviceId = id;
            Name = "Термостат";
            _temperature = 22;
        }

        public override bool Adjust(int temperature)
        {
            if (temperature < 10 || temperature > 35)
            {
                Console.WriteLine("Ошибка: Температура должна быть от 10 до 35°C");
                return false;
            }

            _temperature = temperature;
            Console.WriteLine("Установлена температура: " + temperature + "°C");
            return true;
        }

        public int GetTemperature() => _temperature;
    }
}
