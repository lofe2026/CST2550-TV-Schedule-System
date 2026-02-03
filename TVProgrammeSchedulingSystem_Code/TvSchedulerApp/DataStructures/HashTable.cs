using System;

namespace TvSchedulerApp.DataStructures
{
    public class HashTable<K, V>
    {
        private struct Entry
        {
            public K Key;
            public V Value;

            public Entry(K k, V v)
            {
                Key = k;
                Value = v;
            }
        }

        private SinglyLinkedList<Entry>[] _buckets;
        private int _count;

        public int Count => _count;

        public HashTable(int capacity = 101)
        {
            if (capacity < 5) capacity = 5;
            _buckets = new SinglyLinkedList<Entry>[capacity];
            _count = 0;
        }

        private int GetIndex(K key)
        {
            int h = (key == null) ? 0 : key.GetHashCode();
            if (h == int.MinValue) h = 0;
            h = Math.Abs(h);
            return h % _buckets.Length;
        }

        public void Put(K key, V value)
        {
            int idx = GetIndex(key);
            if (_buckets[idx] == null) _buckets[idx] = new SinglyLinkedList<Entry>();

            // update if exists
            var node = _buckets[idx].Head;
            while (node != null)
            {
                if (Equals(node.Value.Key, key))
                {
                    node.Value = new Entry(key, value);
                    return;
                }
                node = node.Next;
            }

            _buckets[idx].AddFirst(new Entry(key, value));
            _count++;

            if (_count > _buckets.Length * 2)
                Rehash(_buckets.Length * 2 + 1);
        }

        public bool TryGet(K key, out V value)
        {
            int idx = GetIndex(key);
            var bucket = _buckets[idx];
            if (bucket == null)
            {
                value = default(V);
                return false;
            }

            var node = bucket.Head;
            while (node != null)
            {
                if (Equals(node.Value.Key, key))
                {
                    value = node.Value.Value;
                    return true;
                }
                node = node.Next;
            }

            value = default(V);
            return false;
        }

        public bool Remove(K key)
        {
            int idx = GetIndex(key);
            var bucket = _buckets[idx];
            if (bucket == null) return false;

            bool removed = bucket.RemoveFirst(e => Equals(e.Key, key));
            if (removed) _count--;
            return removed;
        }

        private void Rehash(int newCap)
        {
            var old = _buckets;
            _buckets = new SinglyLinkedList<Entry>[newCap];
            _count = 0;

            for (int i = 0; i < old.Length; i++)
            {
                var bucket = old[i];
                if (bucket == null) continue;

                var node = bucket.Head;
                while (node != null)
                {
                    Put(node.Value.Key, node.Value.Value);
                    node = node.Next;
                }
            }
        }
    }
}
