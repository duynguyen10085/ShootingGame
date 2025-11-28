namespace ShootingGame;

using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis; // For NotNull attributes

public sealed class Node<T>
{
    public T Item { get; set; }
    public Node<T>? Next { get; internal set; }
    public Node<T>? Prev { get; internal set; }

    public Node(T item)
    {
        Item = item;
    }
}

public class LinkedList<T> : IEnumerable<T>
{
    public Node<T>? Head { get; protected set; }
    public Node<T>? Tail { get; protected set; }
    public int Count { get; protected set; }

    public LinkedList()
    {
        Head = null;
        Tail = null;
        Count = 0;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IEnumerator<T> GetEnumerator()
    {
        Node<T>? curr = Head;
        while (curr != null)
        {
            yield return curr.Item;
            curr = curr.Next;
        }
    }

    [MemberNotNullWhen(false, nameof(Head))]
    [MemberNotNullWhen(false, nameof(Tail))]
    public bool IsEmpty
    {
        get
        {
            bool h = Head == null;
            bool t = Tail == null;
            if (h ^ t)
                throw new Exception("Head and Tail should either both be null or both non-null.");
            return h;
        }
    }

    public void AddFront(T item)
    {
        Node<T> newNode = new Node<T>(item);
        if (IsEmpty)
        {
            Head = newNode;
            Tail = newNode;
        }
        else
        {
            newNode.Next = Head;
            Head.Prev = newNode;
            Head = newNode;
        }
        Count++;
    }

    public void AddFront(Node<T> node)
    {
        if (IsEmpty)
        {
            Head = node;
            Tail = node;
        }
        else
        {
            node.Next = Head;
            Head.Prev = node;
            Head = node;
        }
        Count++;
    }

    public void AddBack(T item)
    {
        Node<T> newNode = new Node<T>(item);
        if (IsEmpty)
        {
            Head = newNode;
            Tail = newNode;
        }
        else
        {
            Tail.Next = newNode;
            newNode.Prev = Tail;
            Tail = newNode;
        }
        Count++;
    }

    public void AddBack(Node<T> node)
    {
        if (IsEmpty)
        {
            Head = node;
            Tail = node;
        }
        else
        {
            Tail.Next = node;
            node.Prev = Tail;
            Tail = node;
        }
        Count++;
    }

    public void InsertAfter(Node<T> node, T item)
    {
        Node<T> newNode = new Node<T>(item);
        if (node == Tail)
        {
            AddBack(item);
        }
        else
        {
            newNode.Next = node.Next;
            node.Next.Prev = newNode;
            newNode.Prev = node;
            node.Next = newNode;
            Count++;
        }
    }

    public void InsertAfter(Node<T> node, Node<T> newNode)
    {
        if (node == Tail)
        {
            AddBack(newNode);
        }
        else
        {
            newNode.Next = node.Next;
            node.Next.Prev = newNode;
            newNode.Prev = node;
            node.Next = newNode;
            Count++;
        }
    }

    public void InsertBefore(Node<T> node, T item)
    {
        Node<T> newNode = new Node<T>(item);
        if (node == Head)
        {
            AddFront(item);
        }
        else
        {
            newNode.Prev = node.Prev;
            node.Prev.Next = newNode;
            newNode.Next = node;
            node.Prev = newNode;
            Count++;
        }
    }

    public void InsertBefore(Node<T> node, Node<T> newNode)
    {
        if (node == Head)
        {
            AddFront(newNode);
        }
        else
        {
            newNode.Prev = node.Prev;
            node.Prev.Next = newNode;
            newNode.Next = node;
            node.Prev = newNode;
            Count++;
        }
    }

    public Node<T>? FindItem(T item)
    {
        EqualityComparer<T> comparer = EqualityComparer<T>.Default;
        Node<T>? current = Head;
        while (current != null)
        {
            if (comparer.Equals(current.Item, item))
            {
                return current;
            }
            current = current.Next;
        }
        return null;
    }

    public void Remove(Node<T> node)
    {
        if (node == null)
        {
            throw new ArgumentNullException(nameof(node), "Node cannot be null.");
        }

        if (node == Head)
        {
            Head = Head.Next;
            if (Head != null)
            {
                Head.Prev = null;
            }
            else
            {
                Tail = null;
            }
        }
        else if (node == Tail)
        {
            Tail = Tail.Prev;
            if (Tail != null)
            {
                Tail.Next = null;
            }
            else
            {
                Head = null;
            }
        }
        else
        {
            if (node.Prev != null)
            {
                node.Prev.Next = node.Next;
            }

            if (node.Next != null)
            {
                node.Next.Prev = node.Prev;
            }
        }

        node.Next = null;
        node.Prev = null;

        Count--;
    }

    public void Remove(T item)
    {
        Node<T>? nodeToRemove = FindItem(item);
        if (nodeToRemove != null)
        {
            Remove(nodeToRemove);
        }
    }

    public LinkedList<T> SplitAfter(Node<T> node)
    {
        LinkedList<T> newList = new LinkedList<T>();
        if (node == Tail)
        {
            return newList;
        }

        newList.Head = node.Next;
        newList.Tail = Tail;
        newList.Head.Prev = null;

        node.Next = null;
        Tail = node;

        // Calculate the count for the new list and update the count for the current list
        Node<T>? current = newList.Head;
        int newCount = 0;
        while (current != null)
        {
            newCount++;
            current = current.Next;
        }
        newList.Count = newCount;
        Count -= newCount;

        return newList;
    }

    public void AppendAll(LinkedList<T> otherList)
    {
        if (otherList.IsEmpty)
        {
            return;
        }

        if (IsEmpty)
        {
            Head = otherList.Head;
            Tail = otherList.Tail;
        }
        else
        {
            Tail.Next = otherList.Head;
            otherList.Head.Prev = Tail;
            Tail = otherList.Tail;
        }

        Count += otherList.Count;

        otherList.Head = null;
        otherList.Tail = null;
        otherList.Count = 0;
    }
}
