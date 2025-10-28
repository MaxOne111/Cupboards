using UnityEngine;
using Zenject;

public abstract class FactoryBase<T> : PlaceholderFactory<T> where T : MonoBehaviour, ICreatable
{
    public T Create(Vector3 position, Quaternion rotation, Transform parent)
    {
        T obj = Create();
        obj.transform.position = position;
        obj.transform.rotation = rotation;
        obj.transform.SetParent(parent);
        return obj;
    }
}