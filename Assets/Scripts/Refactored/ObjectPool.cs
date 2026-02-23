using UnityEngine;
using System.Collections.Generic;

// Generic object pool. The Factory owns and uses this; no other script should reference it directly.
// The pool has a hard cap equal to its initial size — if the pool is exhausted, the request is
// skipped and a warning is logged so you can tune pool sizes accordingly.
public class ObjectPool<T> where T : Component
{
    private readonly T         _prefab;
    private readonly Transform _parent;
    private readonly int       _cap;
    private readonly Queue<T>  _available = new Queue<T>();

    private int _totalActive = 0; // how many are currently out of the pool

    public ObjectPool(T prefab, int initialSize, Transform parent = null)
    {
        _prefab = prefab;
        _parent = parent;
        _cap    = initialSize;

        // Warm-up: Instantiate is ONLY ever called here
        for (int i = 0; i < initialSize; i++)
        {
            T obj = UnityEngine.Object.Instantiate(prefab, parent);
            obj.gameObject.SetActive(false);
            _available.Enqueue(obj);
        }
    }

    public T Get(Vector3 position, Quaternion rotation)
    {
        if (_available.Count == 0)
        {
            Debug.LogWarning($"[ObjectPool<{typeof(T).Name}>] Pool exhausted (cap: {_cap}). " +
                             $"Spawn skipped. Increase the pool size in GameplayFactory if this happens often.");
            return null;
        }

        T obj = _available.Dequeue();
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.gameObject.SetActive(true);
        _totalActive++;
        return obj;
    }

    public void Release(T obj)
    {
        obj.gameObject.SetActive(false);
        _available.Enqueue(obj);
        _totalActive--;
    }
}