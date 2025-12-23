using System;
using System.Collections;
using System.Collections.Generic;

public class SimpleDictionary<TKey, TValue> : IDictionary<TKey, TValue>, 
                                             IReadOnlyDictionary<TKey, TValue>,
                                             ICollection<KeyValuePair<TKey, TValue>>,
                                             IEnumerable<KeyValuePair<TKey, TValue>>
{
    private class Node
    {
        public TKey Key;
        public TValue Value;
        public Node Next;

        public Node(TKey key, TValue value, Node next = null)
        {
            Key = key;
            Value = value;
            Next = next;
        }
    }

    private Node[] buckets;
    private int count;
    private const int DefaultCapacity = 16;
    private readonly IEqualityComparer<TKey> comparer;

    public SimpleDictionary() : this(DefaultCapacity, EqualityComparer<TKey>.Default) { }

    public SimpleDictionary(int capacity) : this(capacity, EqualityComparer<TKey>.Default) { }

    public SimpleDictionary(int capacity, IEqualityComparer<TKey> comparer)
    {
        if (capacity <= 0)
            throw new ArgumentException("Емкость должна быть больше 0");
        
        this.comparer = comparer ?? EqualityComparer<TKey>.Default;
        buckets = new Node[capacity];
        count = 0;
    }

    public TValue this[TKey key]
    {
        get
        {
            if (TryGetValue(key, out TValue value))
                return value;
            throw new KeyNotFoundException($"Ключ '{key}' не найден");
        }
        set
        {
            int bucketIndex = GetBucketIndex(key);
            Node current = buckets[bucketIndex];

            while (current != null)
            {
                if (comparer.Equals(current.Key, key))
                {
                    current.Value = value;
                    return;
                }
                current = current.Next;
            }

            Add(key, value);
        }
    }

    public ICollection<TKey> Keys
    {
        get
        {
            var keys = new List<TKey>(count);
            foreach (var pair in this)
            {
                keys.Add(pair.Key);
            }
            return keys;
        }
    }

    public ICollection<TValue> Values
    {
        get
        {
            var values = new List<TValue>(count);
            foreach (var pair in this)
            {
                values.Add(pair.Value);
            }
            return values;
        }
    }

    IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys => Keys;
    IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values => Values;

    public int Count => count;

    public bool IsReadOnly => false;

    private int GetBucketIndex(TKey key)
    {
        int hashCode = comparer.GetHashCode(key) & 0x7FFFFFFF;
        return hashCode % buckets.Length;
    }

    public void Add(TKey key, TValue value)
    {
        if (key == null)
            throw new ArgumentNullException(nameof(key));

        int bucketIndex = GetBucketIndex(key);
        Node current = buckets[bucketIndex];

        while (current != null)
        {
            if (comparer.Equals(current.Key, key))
                throw new ArgumentException($"Ключ '{key}' уже существует");
            current = current.Next;
        }

        Node newNode = new Node(key, value, buckets[bucketIndex]);
        buckets[bucketIndex] = newNode;
        count++;
    }

    public void Add(KeyValuePair<TKey, TValue> item)
    {
        Add(item.Key, item.Value);
    }

    public void Clear()
    {
        Array.Clear(buckets, 0, buckets.Length);
        count = 0;
    }

    public bool Contains(KeyValuePair<TKey, TValue> item)
    {
        if (TryGetValue(item.Key, out TValue value))
        {
            return EqualityComparer<TValue>.Default.Equals(value, item.Value);
        }
        return false;
    }

    public bool ContainsKey(TKey key)
    {
        if (key == null)
            throw new ArgumentNullException(nameof(key));

        int bucketIndex = GetBucketIndex(key);
        Node current = buckets[bucketIndex];

        while (current != null)
        {
            if (comparer.Equals(current.Key, key))
                return true;
            current = current.Next;
        }

        return false;
    }

    public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array));
        if (arrayIndex < 0 || arrayIndex > array.Length)
            throw new ArgumentOutOfRangeException(nameof(arrayIndex));
        if (array.Length - arrayIndex < count)
            throw new ArgumentException("Недостаточно места в целевом массиве");

        foreach (var pair in this)
        {
            array[arrayIndex++] = pair;
        }
    }

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        for (int i = 0; i < buckets.Length; i++)
        {
            Node current = buckets[i];
            while (current != null)
            {
                yield return new KeyValuePair<TKey, TValue>(current.Key, current.Value);
                current = current.Next;
            }
        }
    }

    public bool Remove(TKey key)
    {
        if (key == null)
            throw new ArgumentNullException(nameof(key));

        int bucketIndex = GetBucketIndex(key);
        Node current = buckets[bucketIndex];
        Node previous = null;

        while (current != null)
        {
            if (comparer.Equals(current.Key, key))
            {
                if (previous == null)
                    buckets[bucketIndex] = current.Next;
                else
                    previous.Next = current.Next;
                
                count--;
                return true;
            }

            previous = current;
            current = current.Next;
        }

        return false;
    }

    public bool Remove(KeyValuePair<TKey, TValue> item)
    {
        if (Contains(item))
            return Remove(item.Key);
        return false;
    }

    public bool TryGetValue(TKey key, out TValue value)
    {
        if (key == null)
            throw new ArgumentNullException(nameof(key));

        int bucketIndex = GetBucketIndex(key);
        Node current = buckets[bucketIndex];

        while (current != null)
        {
            if (comparer.Equals(current.Key, key))
            {
                value = current.Value;
                return true;
            }
            current = current.Next;
        }

        value = default;
        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}