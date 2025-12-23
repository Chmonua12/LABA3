using System;
using System.Collections;
using System.Collections.Generic;

public class DoublyLinkedList<T> : IList<T>, ICollection<T>, IEnumerable<T>
{
    private class ListNode
    {
        public T Value;
        public ListNode Previous;
        public ListNode Next;

        public ListNode(T value)
        {
            Value = value;
        }
    }

    private ListNode head;
    private ListNode tail;
    private int count;

    public DoublyLinkedList()
    {
        head = null;
        tail = null;
        count = 0;
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException("Индекс вне диапазона");
            
            ListNode node = GetNodeAtIndex(index);
            return node.Value;
        }
        set
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException("Индекс вне диапазона");
            
            ListNode node = GetNodeAtIndex(index);
            node.Value = value;
        }
    }

    public int Count => count;

    public bool IsReadOnly => false;

    private ListNode GetNodeAtIndex(int index)
    {
        if (index < 0 || index >= count)
            return null;

        if (index < count / 2)
        {
            ListNode current = head;
            for (int i = 0; i < index; i++)
            {
                current = current.Next;
            }
            return current;
        }
        else
        {
            ListNode current = tail;
            for (int i = count - 1; i > index; i--)
            {
                current = current.Previous;
            }
            return current;
        }
    }

    public void Add(T item)
    {
        ListNode newNode = new ListNode(item);
        
        if (head == null)
        {
            head = newNode;
            tail = newNode;
        }
        else
        {
            tail.Next = newNode;
            newNode.Previous = tail;
            tail = newNode;
        }
        
        count++;
    }

    public void Clear()
    {
        ListNode current = head;
        while (current != null)
        {
            ListNode next = current.Next;
            current.Previous = null;
            current.Next = null;
            current = next;
        }
        
        head = null;
        tail = null;
        count = 0;
    }

    public bool Contains(T item)
    {
        return IndexOf(item) != -1;
    }

    public void CopyTo(T[] array, int arrayIndex)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array));
        if (arrayIndex < 0)
            throw new ArgumentOutOfRangeException(nameof(arrayIndex));
        if (array.Length - arrayIndex < count)
            throw new ArgumentException("Недостаточно места в целевом массиве");

        ListNode current = head;
        int i = arrayIndex;
        while (current != null)
        {
            array[i] = current.Value;
            current = current.Next;
            i++;
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        ListNode current = head;
        while (current != null)
        {
            yield return current.Value;
            current = current.Next;
        }
    }

    public int IndexOf(T item)
    {
        ListNode current = head;
        int index = 0;
        
        while (current != null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Value, item))
                return index;
            
            current = current.Next;
            index++;
        }
        
        return -1;
    }

    public void Insert(int index, T item)
    {
        if (index < 0 || index > count)
            throw new IndexOutOfRangeException("Индекс вне диапазона");

        if (index == count)
        {
            Add(item);
            return;
        }

        ListNode newNode = new ListNode(item);
        
        if (index == 0)
        {
            newNode.Next = head;
            if (head != null)
                head.Previous = newNode;
            head = newNode;
            
            if (tail == null)
                tail = newNode;
        }
        else
        {
            ListNode current = GetNodeAtIndex(index);
            ListNode previous = current.Previous;
            
            newNode.Previous = previous;
            newNode.Next = current;
            
            previous.Next = newNode;
            current.Previous = newNode;
        }
        
        count++;
    }

    public bool Remove(T item)
    {
        int index = IndexOf(item);
        if (index != -1)
        {
            RemoveAt(index);
            return true;
        }
        return false;
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= count)
            throw new IndexOutOfRangeException("Индекс вне диапазона");

        ListNode nodeToRemove = GetNodeAtIndex(index);
        
        if (nodeToRemove.Previous != null)
            nodeToRemove.Previous.Next = nodeToRemove.Next;
        else
            head = nodeToRemove.Next;
        
        if (nodeToRemove.Next != null)
            nodeToRemove.Next.Previous = nodeToRemove.Previous;
        else
            tail = nodeToRemove.Previous;
        
        nodeToRemove.Previous = null;
        nodeToRemove.Next = null;
        count--;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
