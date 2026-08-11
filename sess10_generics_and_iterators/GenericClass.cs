using System.Collections;

namespace sess10_generics_and_iterators
{
    /// <summary>
    /// Represents a generic collection of items with a specified capacity
    /// </summary>
    /// <typeparam name="T">The type of the elements in the collection</typeparam>
    public class GenericClass<T> : IEnumerable<T>
    {

        public IEnumerator<T> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private readonly List<T> _items;

        /// <summary>
        /// Gets the number of items in the collection
        /// </summary>
        public int Count => _items.Count;

        /// <summary>
        /// Initialises a new instance of the <see cref="GenericClass{T}"/> class with an optional capacity
        /// </summary>
        /// <param name="capacity">The initial capacity of the collection. Defaults to 10 if not specified</param>
        /// <exception cref="ArgumentException">Thrown when the capacity is less than 1.</exception>
        public GenericClass(int capacity = 10)
        {
            if (capacity < 1) throw new ArgumentException("Capacity must be atleast 1!", nameof(capacity));

            _items = new List<T>(capacity);
        }

        /// <summary>
        /// Adds an item to the collection
        /// </summary>
        /// <param name="inputValue">The item to add.</param>
        public void AddItem(T inputValue)
        {
            _items.Add(inputValue);
        }

        /// <summary>
        /// Removes all the items from the collection
        /// </summary>
        public void Clear()
        {
            _items.Clear();
        }

        /// <summary>
        /// Determines whether the collection contains a specific item
        /// </summary>
        /// <param name="item">The item to locate in the collection</param>
        /// <returns><c>True</c> if the item is found; otherwise <c>false</c></returns>
        public bool Contains(T item)
        {
            return _items.Contains(item);
        }

        /// <summary>
        /// Inserts an item at the specified index
        /// </summary>
        /// <param name="index">The zero-based index at which the item should be inserted</param>
        /// <param name="input">the item to insert</param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public void InsertItem(int index, T input)
        {
            if (index < 0 || index > _items.Count) throw new ArgumentOutOfRangeException("index can not be less than 0");
            _items.Insert(index, input);
        }

        /// <summary>
        /// Removes the item at the specified index
        /// </summary>
        /// <param name="index">The zero-based index of the item to remove</param>
        public void RemoveItemAt(int index)
        {
            if (index < 0 || index > _items.Count) throw new ArgumentOutOfRangeException("index can not be less than 0");
            _items.RemoveAt(index);
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index > _items.Count) throw new ArgumentOutOfRangeException("index can not be less than 0");
                return _items[index];
            }
            set
            {
                if (index < 0 || index > _items.Count) throw new ArgumentOutOfRangeException("index can not be less than 0");
                _items[index] = value;
            }
        }

        public override string? ToString()
        {
            return $"The <T> parameter is of type {typeof(T)}" +
                $"\nThe collection contains {Count} items" +
                $"\n" + string.Join("\n", _items);
        }
    }
}