using System;

namespace AppProduct.Module_9.Dz9.Composite
{
    public class FileItem : FileSystemComponent
    {
        public long Size { get; }

        public FileItem(string name, long size) : base(name)
        {
            Size = size;
        }

        public override long GetSize()
        {
            return Size;
        }

        public override void Display(int indent)
        {
            Console.WriteLine(new string(' ', indent) + $"- Файл {Name}, размер {Size} байт");
        }
    }
}
