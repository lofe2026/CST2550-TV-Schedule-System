using System;

namespace TvSchedulerApp.DataStructures
{
    public class DynamicArray<T>
    {
        private T[] _items;
        public int Count { get; private set; }

        public DynamicArray(int capacity = 8)
        {
            if (capacity < 1) capacity = 1;
            _items = new T[capacity];
            Count = 0;
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= Count) throw new IndexOutOfRangeException();
                return _items[index];
            }
            set
            {
                if (index < 0 || index >= Count) throw new IndexOutOfRangeException();
                _items[index] = value;
            }
        }

        public void Add(T item)
        {
            if (Count == _items.Length) Resize(_items.Length * 2);
            _items[Count++] = item;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= Count) throw new IndexOutOfRangeException();

            for (int i = index; i < Count - 1; i++)
                _items[i] = _items[i + 1];

            _items[Count - 1] = default(T);
            Count--;

            if (Count > 0 && Count <= _items.Length / 4)
                Resize(Math.Max(8, _items.Length / 2));
        }

        public bool Contains(Predicate<T> match) => IndexOf(match) >= 0;

        public int IndexOf(Predicate<T> match)
        {
            for (int i = 0; i < Count; i++)
                if (match(_items[i])) return i;
            return -1;
        }

        private void Resize(int newSize)
        {
            T[] newArr = new T[newSize];
            for (int i = 0; i < Count; i++) newArr[i] = _items[i];
            _items = newArr;
        }
    }
}
