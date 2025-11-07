using System;
using AppProduct.Module_9.Dz9.Facade;
using AppProduct.Module_9.Dz9.Composite;

namespace AppProduct.Module_9.Dz9
{
    class Program
    {
        static void Main(string[] args)
        {
            RunHomeTheater();
            Console.WriteLine();
            RunFileSystem();
        }

        private static void RunHomeTheater()
        {
            var facade = new HomeTheaterFacade(
                new TV(),
                new AudioSystem(),
                new DVDPlayer(),
                new GameConsole()
            );

            facade.WatchMovie("Начало");
            facade.SetVolume(4);
            facade.StopMovie();

            Console.WriteLine();

            facade.PlayGame("Space Adventure");
            facade.SetVolume(9);
            facade.TurnOffAll();

            Console.WriteLine();

            facade.ListenMusic();
            facade.SetVolume(2);
            facade.TurnOffAll();
        }

        private static void RunFileSystem()
        {
            var root = new DirectoryItem("Root");
            var docs = new DirectoryItem("Docs");
            var images = new DirectoryItem("Images");

            var file1 = new FileItem("readme.txt", 1024);
            var file2 = new FileItem("report.docx", 20480);
            var img1 = new FileItem("photo1.jpg", 512000);
            var img2 = new FileItem("diagram.png", 128000);

            docs.Add(file1);
            docs.Add(file2);
            images.Add(img1);
            images.Add(img2);

            root.Add(docs);
            root.Add(images);

            root.Display(0);
        }
    }
}
