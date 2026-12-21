using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedC
{
    internal class SafeList <T> 
    {
        private  List<T> items = new();

        public void add (T item)
            => items.Add(item);

        public T GetAt(int index)
        {
            if (index >= 0 && index < items.Count)
                return items[index];
            else
                return default;
        }
    }
}
