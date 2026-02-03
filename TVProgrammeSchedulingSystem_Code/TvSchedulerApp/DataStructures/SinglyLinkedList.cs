using System;

namespace TvSchedulerApp.DataStructures
{
    public class SinglyLinkedList<T>
    {
        public class Node
        {
            public T Value;
            public Node Next;
            public Node(T v) { Value = v; }
        }

        public Node Head { get; private set; }
        public int Count { get; private set; }

        public void AddFirst(T value)
        {
            Node n = new Node(value);
            n.Next = Head;
            Head = n;
            Count++;
        }

        public bool RemoveFirst(Predicate<T> match)
        {
            Node prev = null;
            Node cur = Head;

            while (cur != null)
            {
                if (match(cur.Value))
                {
                    if (prev == null) Head = cur.Next;
                    else prev.Next = cur.Next;

                    Count--;
                    return true;
                }
                prev = cur;
                cur = cur.Next;
            }
            return false;
        }
    }
}
