using System.Collections.Generic;
using UnityEngine;

namespace ProjectSix.Core
{

/// <summary>
/// Generic object pool using a Stack to avoid heap allocations during gameplay.
/// Instantiate is only called during Prewarm() and as a safety fallback when the pool is exhausted.
/// </summary>
/// <typeparam name="T">Any Component type to be pooled.</typeparam>
public class ObjectPool<T> : MonoBehaviour where T : Component
{
    [SerializeField] private T m_Prefab;
    [SerializeField] private int m_InitialSize = 10;

    private readonly Stack<T> m_Pool = new Stack<T>();

    protected virtual void Awake()
    {
        Prewarm();
    }

    /// <summary>
    /// Pre-instantiates m_InitialSize objects and pushes them into the pool.
    /// This is the only place Instantiate is called — never during gameplay.
    /// </summary>
    private void Prewarm()
    {
        for (int i = 0; i < m_InitialSize; i++)
        {
            T obj = CreateNewInstance();
            m_Pool.Push(obj);
        }
    }

    /// <summary>
    /// Retrieves an object from the pool, placing it at the given position and rotation.
    /// If the pool is empty, a new instance is created as a safety measure.
    /// </summary>
    public T Get(Vector3 position, Quaternion rotation)
    {
        T obj = m_Pool.Count > 0 ? m_Pool.Pop() : CreateNewInstance();

        Transform t = obj.transform;
        t.position = position;
        t.rotation = rotation;
        obj.gameObject.SetActive(true);

        (obj as IPoolable)?.OnGetFromPool();
        return obj;
    }

    public void Return(T obj)
    {
        (obj as IPoolable)?.OnReturnToPool();
        obj.gameObject.SetActive(false);
        obj.transform.SetParent(transform);
        m_Pool.Push(obj);
    }

    private T CreateNewInstance()
    {
        T obj = Instantiate(m_Prefab, transform);
        obj.gameObject.SetActive(false);
        return obj;
    }
}

} // namespace ProjectSix.Core
