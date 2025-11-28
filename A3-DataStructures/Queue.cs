namespace ShootingGame;

using System;
using System.Collections;
using System.Collections.Generic;

public class Queue<T> : IEnumerable<T>
{
    public const int DefaultCapacity = 8;

    private T?[] buffer;
    private int start;
    private int end;

    public Queue() : this(DefaultCapacity)
    { }

    public Queue(int capacity)
    {
        buffer = new T[capacity];
        start = 0;
        end = 0;
    }

    public int Count
    {
        get
        {
            if (end >= start)
            {
                return end - start;
            }
            else
            {
                return Capacity - start + end;
            }
        }
    }

    public int Capacity
    {
        get
        {
            return buffer.Length;
        }
    }

    public bool IsEmpty
    {
        get
        {
            return start == end;
        }
    }

    protected void Grow()
    {
        int currentCount = Count;
        T?[] newBuffer = new T[Capacity * 2];
        if (start < end)
        {
            Array.Copy(buffer, start, newBuffer, 0, currentCount);
        }
        else
        {
            Array.Copy(buffer, start, newBuffer, 0, Capacity - start);
            Array.Copy(buffer, 0, newBuffer, Capacity - start, end);
        }
        buffer = newBuffer;
        start = 0;
        end = currentCount;
    }

    public void Enqueue(T item)
    {
        if (Count == Capacity - 1)
        {
            Grow();
        }
        buffer[end] = item;
        end = (end + 1) % Capacity;
    }

    public T Dequeue()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Trying to dequeue from an empty queue.");
        }

        T item = buffer[start];
        buffer[start] = default(T);
        start = (start + 1) % Capacity;
        return item;
    }

    public T Peek()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Trying to peek from an empty queue.");
        }

        return buffer[start];
    }

    public IEnumerator<T> GetEnumerator()
    {
        if (end >= start)
        {
            for (int i = start; i < end; i++)
            {
                yield return buffer[i];
            }
        }
        else
        {
            for (int i = start; i < Capacity; i++)
            {
                yield return buffer[i];
            }
            for (int i = 0; i < end; i++)
            {
                yield return buffer[i];
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
