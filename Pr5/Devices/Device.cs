using System;

namespace Pr5
{
    public abstract class Device
    {
        public string DeviceId { get; set; }
        public string Name { get; set; }
        public bool IsOn { get; protected set; }

        public virtual void TurnOn()
        {
            IsOn = true;
            Console.WriteLine(Name + " включено");
        }

        public virtual void TurnOff()
        {
            IsOn = false;
            Console.WriteLine(Name + " выключено");
        }

        public abstract bool Adjust(int value);
    }
}
