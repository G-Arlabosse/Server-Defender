using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class Factory<T, TEnum> : MonoBehaviour where T : MonoBehaviour, IFactoryObject<TEnum> where TEnum : struct, System.Enum
{
    [SerializeField] private Library<T, TEnum> library = new Library<T, TEnum>();
    [SerializeField] private int nmbPrepared;
    private Dictionary<TEnum,List<T>> components = new Dictionary<TEnum,List<T>>();
    
    static public Factory<T, TEnum> instance;

    private static readonly Vector3 DEFAULT_POSITION = new Vector3(-100, -100, -100);

    private void OnValidate()
    {
        if (library == null)
        {
            library.OnValidate();
        }
    }

    private T Create(TEnum type)
    {
        if (library == null) return null;

        if (!library.Contains(type)) return null;

        GameObject gameObject = Instantiate(library.Get(type), DEFAULT_POSITION, Quaternion.identity);

        T component = gameObject.GetComponent<T>();
        component.Deactivate();

        components[type].Add(component);

        return component;
    }

    public virtual T GetOne(TEnum type)
    {
        int count = components[type].Count;

        for (int i = 0 ; i < count ; i ++)
        {
            
            if (!components[type][i].gameObject.activeSelf)
            {
                return components[type][i];
            }
        }

        return Create(type);
    }

    public virtual void Remove(T objectToRemove)
    {
        objectToRemove.gameObject.SetActive(false);
    }

    private void Start()
    {
        instance = this;

        if (library == null)
        {
            library = GetComponent<Library<T,TEnum>>();
        }

        foreach (TEnum type in System.Enum.GetValues(typeof(TEnum)))
        {
            components[type] = new List<T>();
        }

        foreach (TEnum type in System.Enum.GetValues(typeof(TEnum)))
        {
            for (int i=0; i<nmbPrepared ; i++)
            {
                Create(type);
            }
        }
    }

    public void DisableAll()
    {
        foreach(List<T> comps in components.Values)
        {
            foreach(T comp in comps)
            {
                comp.Deactivate();
            }
        }
    }
}
