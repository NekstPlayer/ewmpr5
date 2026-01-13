using System;

namespace Pr5
{
    public class SmartLight : Device
    {
        private int _brightness;

        public SmartLight(string id = "LIGHT001")
        {
            DeviceId = id;
            Name = "Умная лампа";
            _brightness = 50;
        }

        public override bool Adjust(int brightness)
        {
            if (brightness < 0 || brightness > 100)
            {
                Console.WriteLine("Ошибка: Яркость должна быть от 0 до 100");
                return false;
            }

            _brightness = brightness;
            Console.WriteLine("Установлена яркость: " + brightness + "%");
            return true;
        }

        public int GetBrightness() => _brightness;
    }
}
