using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShatterSurge
{
    public class ComponentPool<T> where T : Component
    {
        private readonly Stack<T> _available = new Stack<T>();
        private readonly Func<T> _factory;
        private readonly Transform _parent;

        public ComponentPool(Func<T> factory, Transform parent, int prewarmCount)
        {
            _factory = factory;
            _parent = parent;
            for (int i = 0; i < prewarmCount; i++)
            {
                T item = CreateNew();
                item.gameObject.SetActive(false);
                _available.Push(item);
            }
        }

        public T Get()
        {
            T item = _available.Count > 0 ? _available.Pop() : CreateNew();
            item.gameObject.SetActive(true);
            return item;
        }

        public void Release(T item)
        {
            if (item == null) return;
            item.gameObject.SetActive(false);
            if (_parent != null && item.transform.parent != _parent)
            {
                item.transform.SetParent(_parent, false);
            }
            _available.Push(item);
        }

        private T CreateNew()
        {
            T item = _factory();
            if (_parent != null && item.transform.parent != _parent)
            {
                item.transform.SetParent(_parent, false);
            }
            return item;
        }
    }
}
