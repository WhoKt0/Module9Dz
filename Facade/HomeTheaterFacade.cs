using System;

namespace AppProduct.Module_9.Dz9.Facade
{
    public class HomeTheaterFacade
    {
        private readonly TV _tv;
        private readonly AudioSystem _audio;
        private readonly DVDPlayer _dvd;
        private readonly GameConsole _console;

        public HomeTheaterFacade(TV tv, AudioSystem audio, DVDPlayer dvd, GameConsole console)
        {
            _tv = tv;
            _audio = audio;
            _dvd = dvd;
            _console = console;
        }

        public void WatchMovie(string title)
        {
            Console.WriteLine("Сценарий: просмотр фильма");
            _tv.TurnOn();
            _audio.TurnOn();
            _audio.SetVolume(7);
            _dvd.InsertDisk(title);
            _dvd.Play();
        }

        public void StopMovie()
        {
            _dvd.Stop();
            TurnOffAll();
        }

        public void PlayGame(string title)
        {
            Console.WriteLine("Сценарий: игра");
            _tv.TurnOn();
            _audio.TurnOn();
            _audio.SetVolume(8);
            _console.TurnOn();
            _console.StartGame(title);
        }

        public void ListenMusic()
        {
            Console.WriteLine("Сценарий: музыка");
            _tv.TurnOn();
            _audio.TurnOn();
            _audio.SetVolume(5);
            Console.WriteLine("Музыка: проигрывание аудио дорожки");
        }

        public void SetVolume(int level)
        {
            _audio.SetVolume(level);
        }

        public void TurnOffAll()
        {
            Console.WriteLine("Отключение мультимедиа центра");
            _dvd.Stop();
            _console.TurnOff();
            _audio.TurnOff();
            _tv.TurnOff();
        }
    }
}
