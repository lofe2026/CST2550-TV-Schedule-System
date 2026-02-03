using System;

namespace TvSchedulerApp.DataStructures
{
    public class AvlTree<TKey, TValue> where TKey : IComparable<TKey>
    {
        private class Node
        {
            public TKey Key;
            public TValue Value;
            public Node Left;
            public Node Right;
            public int Height;

            public Node(TKey key, TValue value)
            {
                Key = key;
                Value = value;
                Height = 1;
            }
        }

        private Node _root;
        public int Count { get; private set; }

        private int Height(Node n) => n == null ? 0 : n.Height;
        private int Balance(Node n) => n == null ? 0 : Height(n.Left) - Height(n.Right);

        private void UpdateHeight(Node n)
        {
            int hl = Height(n.Left);
            int hr = Height(n.Right);
            n.Height = (hl > hr ? hl : hr) + 1;
        }

        private Node RotateRight(Node y)
        {
            Node x = y.Left;
            Node t2 = x.Right;

            x.Right = y;
            y.Left = t2;

            UpdateHeight(y);
            UpdateHeight(x);

            return x;
        }

        private Node RotateLeft(Node x)
        {
            Node y = x.Right;
            Node t2 = y.Left;

            y.Left = x;
            x.Right = t2;

            UpdateHeight(x);
            UpdateHeight(y);

            return y;
        }

        public void Insert(TKey key, TValue value) => _root = Insert(_root, key, value);

        private Node Insert(Node node, TKey key, TValue value)
        {
            if (node == null)
            {
                Count++;
                return new Node(key, value);
            }

            int cmp = key.CompareTo(node.Key);
            if (cmp < 0) node.Left = Insert(node.Left, key, value);
            else if (cmp > 0) node.Right = Insert(node.Right, key, value);
            else
            {
                node.Value = value; // update
                return node;
            }

            UpdateHeight(node);
            int bal = Balance(node);

            if (bal > 1 && key.CompareTo(node.Left.Key) < 0) return RotateRight(node);      // LL
            if (bal < -1 && key.CompareTo(node.Right.Key) > 0) return RotateLeft(node);     // RR

            if (bal > 1 && key.CompareTo(node.Left.Key) > 0)                                // LR
            {
                node.Left = RotateLeft(node.Left);
                return RotateRight(node);
            }

            if (bal < -1 && key.CompareTo(node.Right.Key) < 0)                              // RL
            {
                node.Right = RotateRight(node.Right);
                return RotateLeft(node);
            }

            return node;
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            Node cur = _root;
            while (cur != null)
            {
                int cmp = key.CompareTo(cur.Key);
                if (cmp == 0)
                {
                    value = cur.Value;
                    return true;
                }
                cur = (cmp < 0) ? cur.Left : cur.Right;
            }
            value = default(TValue);
            return false;
        }

        public bool Remove(TKey key)
        {
            int before = Count;
            _root = Remove(_root, key);
            return Count < before;
        }

        private Node Remove(Node node, TKey key)
        {
            if (node == null) return null;

            int cmp = key.CompareTo(node.Key);
            if (cmp < 0) node.Left = Remove(node.Left, key);
            else if (cmp > 0) node.Right = Remove(node.Right, key);
            else
            {
                if (node.Left == null || node.Right == null)
                {
                    Node temp = node.Left ?? node.Right;
                    Count--;
                    return temp;
                }

                Node succ = node.Right;
                while (succ.Left != null) succ = succ.Left;

                node.Key = succ.Key;
                node.Value = succ.Value;
                node.Right = Remove(node.Right, succ.Key);
            }

            UpdateHeight(node);
            int bal = Balance(node);

            if (bal > 1 && Balance(node.Left) >= 0) return RotateRight(node);
            if (bal > 1 && Balance(node.Left) < 0)
            {
                node.Left = RotateLeft(node.Left);
                return RotateRight(node);
            }

            if (bal < -1 && Balance(node.Right) <= 0) return RotateLeft(node);
            if (bal < -1 && Balance(node.Right) > 0)
            {
                node.Right = RotateRight(node.Right);
                return RotateLeft(node);
            }

            return node;
        }

        public void InOrder(Action<TKey, TValue> visit) => InOrder(_root, visit);

        private void InOrder(Node node, Action<TKey, TValue> visit)
        {
            if (node == null) return;
            InOrder(node.Left, visit);
            visit(node.Key, node.Value);
            InOrder(node.Right, visit);
        }
    }
}
