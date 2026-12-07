using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;

public class Library<T, TEnum> : MonoBehaviour where T : MonoBehaviour where TEnum : struct, System.Enum
{
    public Dictionary<TEnum, UnitInput> library = new Dictionary<TEnum, UnitInput>();

    [Serializable]
    public class UnitInput
    {
        public TEnum id;
        public GameObject gameObject;

        public UnitInput(TEnum id, GameObject gameObject)
        {
            this.id = id;
            this.gameObject = gameObject;
        }
    }

    [SerializeField] private List<UnitInput> datas = new List<UnitInput>();

    private void ClearList()
    {
        datas.Clear();

        foreach (TEnum type in Enum.GetValues(typeof(TEnum)))
        {
            datas.Add(new UnitInput(type, null));
        }
    }

    private void UpdateList()
    {
        ClearList();

        foreach(UnitInput data in datas)
        {
            if (library.Keys.Contains(data.id))
                data.gameObject = library[data.id].gameObject;
        }
    }

    private void CheckList()
    {
        foreach(UnitInput data in datas)
        {
            if (library.Keys.Contains(data.id) && 
                library[data.id].gameObject != null && 
                library[data.id].gameObject.GetComponent<T>() == null)
            {
                library[data.id].gameObject = null;
            }
        }
    }

    private void UpdateDict()
    {
        library.Clear();
        foreach (UnitInput data in datas)
        {
            if (!library.Keys.Contains(data.id))
                library[data.id] = data;
            else if (library[data.id].gameObject != null)
                library[data.id] = data;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CheckList();
        UpdateDict();
        UpdateList();
    }

    private void OnValidate()
    {  
        CheckList();
        UpdateDict();
        UpdateList();
    }

    public UnitInput GetAllInfo(TEnum type)
    {
        return library[type];
    }
    

    public GameObject Get(TEnum type)
    {
        return library[type].gameObject;
    }

    public bool Contains(TEnum type)
    {
        return library.Keys.Contains(type);
    }
}
