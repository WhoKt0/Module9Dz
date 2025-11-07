using System;

namespace AppProduct.Module_9.Dz9.Composite
{
    public abstract class FileSystemComponent
    {
        public string Name { get; }

        protected FileSystemComponent(string name)
        {
            Name = name;
        }

        public abstract long GetSize();
        public abstract void Display(int indent);

        public virtual void Add(FileSystemComponent component)
        {
            throw new NotSupportedException();
        }

        public virtual void Remove(FileSystemComponent component)
        {
            throw new NotSupportedException();
        }
    }
}
