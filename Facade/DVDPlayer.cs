using System;

namespace AppProduct.Module_9.Dz9.Facade
{
    public class DVDPlayer
    {
        private string _currentDisk;

        public void InsertDisk(string title)
        {
            _currentDisk = title;
            Console.WriteLine($"DVD: диск \"{title}\" вставлен");
        }

        public void Play()
        {
            if (string.IsNullOrWhiteSpace(_currentDisk))
            {
                Console.WriteLine("DVD: нет диска для воспроизведения");
                return;
            }
            Console.WriteLine($"DVD: воспроизведение \"{_currentDisk}\"");
        }

        public void Pause()
        {
            Console.WriteLine("DVD: пауза");
        }

        public void Stop()
        {
            Console.WriteLine("DVD: стоп");
        }
    }
}
