using System;

namespace AppProduct.Module_9.Dz9.Facade
{
    public class AudioSystem
    {
        private int _volume = 5;

        public void TurnOn()
        {
            Console.WriteLine("Аудиосистема: включена");
        }

        public void TurnOff()
        {
            Console.WriteLine("Аудиосистема: выключена");
        }

        public void SetVolume(int level)
        {
            if (level < 0) level = 0;
            if (level > 10) level = 10;
            _volume = level;
            Console.WriteLine($"Аудиосистема: громкость {_volume}");
        }

        public void VolumeUp()
        {
            SetVolume(_volume + 1);
        }

        public void VolumeDown()
        {
            SetVolume(_volume - 1);
        }
    }
}
