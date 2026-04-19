using MyLinkedListLib;
using System.Collections;
namespace MyPriorityQueueLib;

public delegate bool MyRule<T>(T item);
public class MyPriorityQueue<T> : IEnumerable<T>
{
    private readonly MyRule<T>?_rule;

    private MyLinkedList<T> _items = new MyLinkedList<T>();

    public MyPriorityQueue(MyRule<T>? rule )
    {
        _rule = rule;
    }
    public int Count => _items.Count;
    public void Enqueue(T item)
    {
        if (_rule != null && !_rule(item))
            return;
        _items.AddLast(item);
    }

    public T Peek()
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("Queue is empty.");
        return _items.Head.Value;
    }
    public T Dequeue()
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("Queue is empty.");
        T value = _items.Head.Value;
        _items.RemoveFirst();
        return value;
    }
    public IEnumerator<T> GetEnumerator()
    {
        return _items.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}