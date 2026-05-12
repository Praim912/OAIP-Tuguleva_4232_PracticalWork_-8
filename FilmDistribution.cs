using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OAIP_Practika_8
{
    public class FilmDistribution<T> : IEnumerable<T>
    {
        private T[] _items;
        private int _count = 0;
        private const int _defaultCapacity = 4;

        public FilmDistribution()
        {
            _items = new T[_defaultCapacity];
        }

        public void Add(T item)
        {
            EnsureCapacity(_count + 1);
            _items[_count++] = item;
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > _count)
                throw new ArgumentOutOfRangeException(nameof(index));

            EnsureCapacity(_count + 1);
            for (int i = _count; i > index; i--)
                _items[i] = _items[i - 1];
            _items[index] = item;
            _count++;
        }

        public void AddRange(FilmDistribution<T> otherList)
        {
            EnsureCapacity(_count + otherList._count);
            for (int i = 0; i < otherList._count; i++)
                _items[_count++] = otherList._items[i];
        }

        public void InsertRange(int index, FilmDistribution<T> otherList)
        {
            if (index < 0 || index > _count)
                throw new ArgumentOutOfRangeException(nameof(index));

            EnsureCapacity(_count + otherList._count);
            for (int i = _count; i > index; i--)
                _items[i + otherList._count - 1] = _items[i - 1];

            for (int i = 0; i < otherList._count; i++)
                _items[index + i] = otherList._items[i];

            _count += otherList._count;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= _count)
                throw new ArgumentOutOfRangeException(nameof(index));

            for (int i = index; i < _count - 1; i++)
                _items[i] = _items[i + 1];
            _count--;
        }

        public void RemoveLast()
        {
            if (_count == 0)
                throw new InvalidOperationException("Список пуст");
            _count--;
        }

        public void RemoveRange(int firstIndex, int secondIndex)
        {
            if (firstIndex < 0 || secondIndex >= _count || firstIndex > secondIndex)
                throw new ArgumentOutOfRangeException();

            int rangeLength = secondIndex - firstIndex + 1;
            for (int i = firstIndex; i < _count - rangeLength; i++)
                _items[i] = _items[i + rangeLength];
            _count -= rangeLength;
        }

        public void Clear()
        {
            _count = 0;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= _count)
                throw new ArgumentOutOfRangeException(nameof(index));
            return _items[index];
        }

        public void Print()
        {
            for (int i = 0; i < _count; i++)
                Console.WriteLine(_items[i]);
        }

        public int Count => _count;

        public T Find(Predicate<T> match)
        {
            for (int i = 0; i < _count; i++)
                if (match(_items[i]))
                    return _items[i];
            return default(T);
        }

        private void EnsureCapacity(int minCapacity)
        {
            if (_items.Length < minCapacity)
            {
                int newCapacity = _items.Length == 0 ? _defaultCapacity : _items.Length * 2;
                if (newCapacity < minCapacity) newCapacity = minCapacity;
                Array.Resize(ref _items, newCapacity);
            }
        }

        public void Sort(int index)
        {
            Array.Sort(_items, 0, _count);
            if (index == 0) 
                Array.Reverse(_items, 0, _count);
        }

        public void Reverse()
        {
            Array.Reverse(_items, 0, _count);
        }

        public void Distinct()
        {
            List<T> uniqueItems = new List<T>();
            for (int i = 0; i < _count; i++)
            {
                if (!uniqueItems.Contains(_items[i]))
                    uniqueItems.Add(_items[i]);
            }
            _items = uniqueItems.ToArray();
            _count = uniqueItems.Count;
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < _count; i++)
                yield return _items[i];
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
