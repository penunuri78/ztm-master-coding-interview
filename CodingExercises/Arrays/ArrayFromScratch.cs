using System;

namespace CodingExercises.Arrays;

public class ArrayFromScratch
{
    /*
    Build an array from scratch, without using the built-in array data structure.
    This is a simplified example of how an array might be implemented in C#.
    */

    public class MyArray<T>
    {
        private T[] _data;
        private int _length;

        public int Count => _length;

        public MyArray(int? capacity = null)
        {
            var initialCapacity = capacity ?? 0;
            if (initialCapacity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity));
            }

            _data = new T[initialCapacity];
            _length = 0;
        }

        public void Push(T item)
        {
            if (_length == _data.Length)
            {
                var newCapacity = _data.Length == 0 ? 1 : _data.Length * 2;
                var newItems = new T[newCapacity];

                for (int i = 0; i < _length; i++)
                {
                    newItems[i] = _data[i];
                }

                _data = newItems;
            }

            _data[_length] = item;
            _length++;
        }

        // public T? Get(int index)
        // {
        //     if (index >= 0 && index < _length)
        //     {
        //         return _data[index];
        //     }

        //     return default;
        // }

        // More fancy
        public bool TryGet(int index, out T? value)
        {
            if (index < 0 || index >= _length)
            {
                value = default;
                return false;
            }

            value = _data[index];
            return true;
        }

        // public void Pop()
        // {
        //     if (_length > 0)
        //     {
        //         _length--;
        //         _data[_length] = default!;
        //     }
        // }

        // More fancy
        public bool TryPop(out T? value)
        {
            if (_length == 0)
            {
                value = default;
                return false;
            }

            _length--;
            value = _data[_length];
            _data[_length] = default!;
            return true;
        }

        public void Delete(int index)
        {
            if (index < 0 || index >= _length)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            ShiftItems(index);
            _length--;
            _data[_length] = default!;
        }

        private void ShiftItems(int index)
        {
            for (int i = index; i < _length - 1; i++)
            {
                _data[i] = _data[i + 1];
            }
        }

        public void Print()
        {
            Console.WriteLine($"Array length: {_length}");
            Console.Write("Data: ");
            for (int i = 0; i < _length; i++)
            {
                Console.Write(_data[i] + " ");
            }

            Console.WriteLine();
        }
    }
}
