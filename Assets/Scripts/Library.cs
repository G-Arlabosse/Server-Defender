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
    // Seule donnée réellement sérialisée par Unity.
    [SerializeField] private List<UnitInput<TEnum>> datas = new List<UnitInput<TEnum>>();

    // Unity ne sérialise pas les Dictionary : on le reconstruit à la demande.
    [NonSerialized] private Dictionary<TEnum, UnitInput<TEnum>> library;

    // ---------- Accès ----------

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

    // ---------- Dictionnaire (lazy) ----------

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

            // En cas de doublon, on garde l'entrée qui a un GameObject assigné.
            if (!library.ContainsKey(data.id) || library[data.id].gameObject == null)
                library[data.id] = data;
        }
    }

    // ---------- Liste (une entrée par valeur de l'enum) ----------

    // Garde les GameObjects déjà assignés, ajoute les valeurs manquantes,
    // retire les valeurs d'enum qui n'existent plus et les doublons.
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

    // Retire les GameObjects qui n'ont pas le composant T.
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

    // ---------- À appeler depuis le MonoBehaviour propriétaire ----------

    public void OnValidate()
    {
        SyncList();
        CheckList();
        library = null; // sera reconstruit au prochain accès
    }

    // Remplace ton ancien OnGUI (qui ne peut pas être appelé sur une classe simple).
    public void WarnMissing()
    {
        foreach (UnitInput<TEnum> data in datas)
        {
            if (data.gameObject == null)
                Debug.LogWarning($"[Library] Missing prefab for {data.id}");
        }
    }

    // ---------- ISerializationCallbackReceiver ----------
    // N'appelle pas d'API Unity ici : ces callbacks peuvent s'exécuter hors du thread principal.

    public void OnBeforeSerialize()
    {
        SyncList();
    }

    public void OnAfterDeserialize()
    {
        library = null; // reconstruit à la demande
    }
}