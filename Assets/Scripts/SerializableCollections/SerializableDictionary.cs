
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SerializableDictionary<TKey, TValue> : ISerializationCallbackReceiver
{
    [SerializeField] private List<TKey> keys = new();
    [SerializeField] private List<TValue> values = new();

    [NonSerialized] private Dictionary<TKey, TValue> dictionary = new ();
    [NonSerialized] private bool hasDuplicateKeys;

    public int Count
    {
        get
        {
            return dictionary.Count;
        }
    }

    public bool HasDuplicateKeys
    {
        get
        {
            return hasDuplicateKeys;
        }
    }
    public List<TKey> Keys()
    {
        return new List<TKey>(keys);
    }

    public List<TValue> Values()
    {
        return new List<TValue>(values);
    }

    int FindKeyIndexInKeysList(TKey key)
    {
        for (int i = 0; i < keys.Count; i++)
        {
            if (EqualityComparer<TKey>.Default.Equals(keys[i], key))
            {
                return i;
            }
        }
        return -1;
    }

    public void Set(TKey key, TValue value)
    {
        if (dictionary.ContainsKey(key))
        {
            dictionary[key] = value;

            int index = FindKeyIndexInKeysList(key);

            if (index >= 0)
            {
                values[index] = value;
            }
        }
        else
        {
            dictionary.Add(key, value);
            keys.Add(key);
            values.Add(value);
        }
    }

    public TValue this[TKey key]
    {
        get
        {
            return dictionary[key];
        }
        set
        {
            Set(key, value);
        }
    }

    public bool ContainsKey(TKey key)
    {
        return dictionary.ContainsKey(key);
    }

    public bool TryGetValue(TKey key, out TValue value)
    {
        return dictionary.TryGetValue(key, out value);
    }

    public bool Add(TKey key, TValue value)
    {
        if (dictionary.ContainsKey(key))
        {
            return false;
        }

        dictionary.Add(key, value);
        keys.Add(key);
        values.Add(value);

        return true;
    }

    
    public bool Remove(TKey key)
    {
        bool removedFromDictionary = dictionary.Remove(key);

        if (!removedFromDictionary)
        {
            return false;
        }

        int index = FindKeyIndexInKeysList(key);

        if (index >= 0)
        {
            keys.RemoveAt(index);
            values.RemoveAt(index);
        }

        return true;
    }

    public void Clear()
    {
        dictionary.Clear();
        keys.Clear();
        values.Clear();
        hasDuplicateKeys = false;
    }

    public Dictionary<TKey, TValue> ReturnDictCopy()
    {
        return new Dictionary<TKey, TValue>(dictionary);
    }

    public void OnBeforeSerialize()
    {
        MakeListsSameSize();
    }

    public void OnAfterDeserialize()
    {
        RebuildDictionary();
    }
    void MakeListsSameSize()
    {
        if (keys == null)
        {
            keys = new List<TKey>();
        }

        if (values == null)
        {
            values = new List<TValue>();
        }

        int count = Math.Min(keys.Count, values.Count);

        if (keys.Count > count)
        {
            keys.RemoveRange(count, keys.Count - count);
        }

        if (values.Count > count)
        {
            values.RemoveRange(count, values.Count - count);
        }
    }
    void RebuildDictionary()
    {
        dictionary = new Dictionary<TKey, TValue>();
        hasDuplicateKeys = false;

        MakeListsSameSize();

        for (int i = 0; i < keys.Count; i++)
        {
            TKey key = keys[i];

            if (ReferenceEquals(key, null))
            {
                continue;
            }

            if (dictionary.ContainsKey(key))
            {
                hasDuplicateKeys = true;
                continue;
            }
            dictionary.Add(key, values[i]);
        }
    }

    
}
