using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class UnitInput<TEnum> where TEnum : struct, Enum
{
    public TEnum id;
    public GameObject gameObject;

    public UnitInput(TEnum id, GameObject gameObject)
    {
        this.id = id;
        this.gameObject = gameObject;
    }
}

[Serializable]
public class Library<T, TEnum> : ISerializationCallbackReceiver
    where T : MonoBehaviour
    where TEnum : struct, Enum
{
    [SerializeField] private List<UnitInput<TEnum>> datas = new List<UnitInput<TEnum>>();
    [NonSerialized] private Dictionary<TEnum, UnitInput<TEnum>> library;

    // ---------- Access ----------

    public UnitInput<TEnum> GetAllInfo(TEnum type)
    {
        return Dict[type];
    }

    public GameObject Get(TEnum type)
    {
        return Dict[type].gameObject;
    }

    public bool Contains(TEnum type)
    {
        return Dict.ContainsKey(type);
    }

    // ---------- Dictionary (lazy) ----------

    private Dictionary<TEnum, UnitInput<TEnum>> Dict
    {
        get
        {
            if (library == null)
                RebuildDict();
            return library;
        }
    }

    private void RebuildDict()
    {
        library = new Dictionary<TEnum, UnitInput<TEnum>>();

        foreach (UnitInput<TEnum> data in datas)
        {
            if (data == null) continue;

            // if library already contains the key, we check if the existing entry's GameObject is null before replacing it
            if (!library.ContainsKey(data.id) || library[data.id].gameObject == null)
                library[data.id] = data;
        }
    }


    // Adds or updates the list of UnitInput<TEnum> based on the current enum values.
    private void SyncList()
    {
        var existing = new Dictionary<TEnum, UnitInput<TEnum>>();
        foreach (UnitInput<TEnum> data in datas)
        {
            if (data == null) continue;
            if (!existing.ContainsKey(data.id) || existing[data.id].gameObject == null)
                existing[data.id] = data;
        }

        datas.Clear();
        foreach (TEnum value in Enum.GetValues(typeof(TEnum)).Cast<TEnum>().Distinct())
        {
            datas.Add(existing.TryGetValue(value, out UnitInput<TEnum> entry)
                ? entry
                : new UnitInput<TEnum>(value, null));
        }
    }

    // Remove entries from the list where the GameObject does not have the required component T.
    private void CheckList()
    {
        foreach (UnitInput<TEnum> data in datas)
        {
            if (data.gameObject != null && data.gameObject.GetComponent<T>() == null)
            {
                Debug.LogWarning($"[Library] {data.gameObject.name} n'a pas de composant {typeof(T).Name} (entrée {data.id}).");
                data.gameObject = null;
            }
        }
    }

    // ---------- call from the MonoBehaviour parent ----------

    public void OnValidate()
    {
        SyncList();
        CheckList();
        library = null;
    }


    public void OnBeforeSerialize()
    {
        SyncList();
    }

    public void OnAfterDeserialize()
    {
        library = null;
    }
}