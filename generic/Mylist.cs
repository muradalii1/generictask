

namespace generic
{
    internal class Mylist<T>
    {
        private T[] _items;
        public void Clear()
        {
                       _items = new T[0];

        }
        
        public int Capacity
        {
            get { return _items.Length; }
        }
        public int Add(T item)
        {
            Array.Resize(ref _items, _items.Length + 1);
            _items[_items.Length - 1] = item;
            return _items.Length - 1;
        }
        public int Count
        {
            get { return _items.Length; }
        }
        public int IndexOf(T item)
        {
            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i].Equals(item))
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
