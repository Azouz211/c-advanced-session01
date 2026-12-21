using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedC.Generics
{
    internal class Container<T> where T : IRepository<T>
    {

        public T First { get; set; }
        public T Second { get; set; }
        public Container(T first, T second)
        {
            First = first;
            Second = second;
        }
        public void add(T value)
        {
            Console.WriteLine($"Value added: {value}");
        }

        public T get(T value)
        {
            Console.WriteLine($"Value retrieved: {value}");
            return value;
        }

        public void swap()
        {
            T temp = First;
            First = Second;
            Second = temp;

            Console.WriteLine($"Values swapped: First = {First}, Second = {Second}");

        }

        //public static T Max(T a, T b) where T : IComparable<T>
        //{
        //    return a.CompareTo(b) > 0 ? a : b;
        //}
    }
}
