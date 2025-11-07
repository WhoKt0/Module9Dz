using System;

namespace AppProduct.Module_9.Dz9.Facade
{
    public class TV
    {
        public void TurnOn()
        {
            Console.WriteLine("TV: включен");
        }

        public void TurnOff()
        {
            Console.WriteLine("TV: выключен");
        }

        public void SetChannel(int channel)
        {
            Console.WriteLine($"TV: выбран канал {channel}");
        }
    }
}
