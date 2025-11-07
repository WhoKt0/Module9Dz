using System;
using System.Collections.Generic;
using System.Linq;

namespace AppProduct.Module_9.Dz9.Composite
{
    public class DirectoryItem : FileSystemComponent
    {
        private readonly List<FileSystemComponent> _children = new();

        public DirectoryItem(string name) : base(name)
        {
        }

        public override void Add(FileSystemComponent component)
        {
            if (_children.Any(c => string.Equals(c.Name, component.Name, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine($"Компонент с именем {component.Name} уже есть в {Name}");
                return;
            }
            _children.Add(component);
        }

        public override void Remove(FileSystemComponent component)
        {
            var existing = _children.FirstOrDefault(c => ReferenceEquals(c, component) || string.Equals(c.Name, component.Name, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                Console.WriteLine($"Компонент {component.Name} не найден в {Name}");
                return;
            }
            _children.Remove(existing);
        }

        public override long GetSize()
        {
            return _children.Sum(c => c.GetSize());
        }

        public override void Display(int indent)
        {
            Console.WriteLine(new string(' ', indent) + $"+ Папка {Name}, размер {GetSize()} байт");
            foreach (var c in _children)
                c.Display(indent + 2);
        }
    }
}
