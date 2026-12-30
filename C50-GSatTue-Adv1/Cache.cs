using System;
using System.Collections.Generic;

namespace C50_GSatTue_Adv1
{
    #region Q20
    internal class Cache<TKey, TValue> where TKey : notnull
    {
        private List<Pair<TKey, TValue>> items = new List<Pair<TKey, TValue>>();

        public void Add(TKey key, TValue value)
        {
            items.Add(new Pair<TKey, TValue>(key, value));
        }

        public TValue Get(TKey key)
        {
            foreach (var item in items)
            {
                if (item.First.Equals(key))
                    return item.Second;
            }

            throw new KeyNotFoundException("Key not found!");
        }

        public void Remove(TKey key)
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].First.Equals(key))
                {
                    items.RemoveAt(i);
                    return;
                }
            }
        }

        public bool Contains(TKey key)
        {
            foreach (var item in items)
            {
                if (item.First.Equals(key))
                    return true;
            }

            return false;
        }
    }
    #endregion
}
