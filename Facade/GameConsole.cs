using System;

namespace AppProduct.Module_9.Dz9.Facade
{
    public class GameConsole
    {
        private string _currentGame;

        public void TurnOn()
        {
            Console.WriteLine("Консоль: включена");
        }

        public void TurnOff()
        {
            Console.WriteLine("Консоль: выключена");
        }

        public void StartGame(string title)
        {
            _currentGame = title;
            Console.WriteLine($"Консоль: запуск игры \"{title}\"");
        }
    }
}
