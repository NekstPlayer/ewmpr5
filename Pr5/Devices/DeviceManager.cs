using System;
using System.Collections.Generic;

namespace Pr5
{
    public class DeviceManager
    {
        private List<Device> _devices = new List<Device>();

        public void AddDevice(Device device)
        {
            _devices.Add(device);
            Console.WriteLine("Добавлено устройство: " + device.Name + " (ID: " + device.DeviceId + ")");
        }

        public void TurnOnAllDevices()
        {
            Console.WriteLine("Включение всех устройств:");
            foreach (var device in _devices)
            {
                device.TurnOn();
            }
        }
        public bool AdjustDevice(int index, int value)
        {
            if (index >= 0 && index < _devices.Count)
            {
                return _devices[index].Adjust(value);
            }
            Console.WriteLine("Ошибка: Устройство с индексом " + index + " не найдено");
            return false;
        }
        public void DisplayDevices()
        {
            Console.WriteLine("Список устройств:");
            for (int i = 0; i < _devices.Count; i++)
            {
                Console.WriteLine(i + ". " + _devices[i].Name + " (ID: " + _devices[i].DeviceId + ") - " +
                                  (_devices[i].IsOn ? "Включено" : "Выключено"));
            }
        }
    }
}
