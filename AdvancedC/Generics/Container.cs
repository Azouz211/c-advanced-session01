using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedC.Generics
{
    internal class Container <T>
    {
        public void add(T value)
        {
            Console.WriteLine($"Value added: {value}");
        }

        public T get(T value)
        {
            Console.WriteLine($"Value retrieved: {value}");
            return value;
        }

        public void swap(T First, T Second)
        {
            T temp = First;
            First = Second;
            Second = temp;
      
        }
    }
}
