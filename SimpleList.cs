using System;
using System.Collections;
using System.Collections.Generic;

public class SimpleList : IList, ICollection, IEnumerable
{
    private object[] items;
    private int size;
    private int capacity;
    private const int DefaultCapacity = 4;

    public SimpleList()
    {
        capacity = DefaultCapacity;
        items = new object[capacity];
        size = 0;
    }

    public SimpleList(int initialCapacity)
    {
        if (initialCapacity < 0)
            throw new ArgumentException("Емкость не может быть отрицательной");
        
        capacity = initialCapacity;
        items = new object[capacity];
        size = 0;
    }

    public int Count => size;

    public bool IsReadOnly => false;

    public bool IsFixedSize => false;

    public bool IsSynchronized => false;

    public object SyncRoot => this;

    public object this[int index]
    {
        get
        {
            if (index < 0 || index >= size)
                throw new IndexOutOfRangeException("Индекс вне диапазона");
            return items[index];
        }
        set
        {
            if (index < 0 || index >= size)
                throw new IndexOutOfRangeException("Индекс вне диапазона");
            items[index] = value;
        }
    }

    public int Add(object value)
    {
        EnsureCapacity();
        items[size] = value;
        size++;
        return size - 1;
    }

    public void AddRange(ICollection collection)
    {
        if (collection == null)
            throw new ArgumentNullException(nameof(collection));

        EnsureCapacity(size + collection.Count);
        
        foreach (var item in collection)
        {
            items[size] = item;
            size++;
        }
    }

    private void EnsureCapacity(int minCapacity = 0)
    {
        if (minCapacity == 0)
            minCapacity = size + 1;

        if (minCapacity > capacity)
        {
            int newCapacity = capacity * 2;
            if (newCapacity < minCapacity)
                newCapacity = minCapacity;

            var newItems = new object[newCapacity];
            Array.Copy(items, 0, newItems, 0, size);
            items = newItems;
            capacity = newCapacity;
        }
    }

    public void Clear()
    {
        for (int i = 0; i < size; i++)
        {
            items[i] = null;
        }
        size = 0;
    }

    public bool Contains(object value)
    {
        return IndexOf(value) != -1;
    }

    public void CopyTo(Array array, int index)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array));
        if (index < 0)
            throw new ArgumentOutOfRangeException(nameof(index));
        if (array.Length - index < size)
            throw new ArgumentException("Недостаточно места в целевом массиве");

        Array.Copy(items, 0, array, index, size);
    }

    public IEnumerator GetEnumerator()
    {
        for (int i = 0; i < size; i++)
        {
            yield return items[i];
        }
    }

    public int IndexOf(object value)
    {
        for (int i = 0; i < size; i++)
        {
            if (Equals(items[i], value))
                return i;
        }
        return -1;
    }

    public void Insert(int index, object value)
    {
        if (index < 0 || index > size)
            throw new IndexOutOfRangeException("Индекс вне диапазона");

        EnsureCapacity();
        
        if (index < size)
        {
            Array.Copy(items, index, items, index + 1, size - index);
        }
        
        items[index] = value;
        size++;
    }

    public void Remove(object value)
    {
        int index = IndexOf(value);
        if (index != -1)
        {
            RemoveAt(index);
        }
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= size)
            throw new IndexOutOfRangeException("Индекс вне диапазона");

        size--;
        if (index < size)
        {
            Array.Copy(items, index + 1, items, index, size - index);
        }
        items[size] = null;
    }

    public object[] ToArray()
    {
        var result = new object[size];
        Array.Copy(items, 0, result, 0, size);
        return result;
    }
}