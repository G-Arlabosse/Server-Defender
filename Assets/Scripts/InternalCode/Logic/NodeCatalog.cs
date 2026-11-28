using System.Collections.Generic;
using System;
using UnityEngine;

public class NodeCatalog : MonoBehaviour
{
    static readonly List<(string category, string title, Type type)> Catalog = BuildCatalog();

    static List<(string category, string title, Type type)> BuildCatalog()
    {
        var list = new List<(string category, string title, Type type)>();
        foreach (var t in typeof(Node).Assembly.GetTypes())
        {
            if (!typeof(Node).IsAssignableFrom(t) || t.IsAbstract) continue;
            if (t.GetConstructor(Type.EmptyTypes) == null) continue;
            var n = (Node)Activator.CreateInstance(t);
            list.Add((n.Category, n.Title, t));
        }
        list.Sort((a, b) =>
        {
            int c = string.Compare(a.category, b.category, StringComparison.Ordinal);
            return c != 0 ? c : string.Compare(a.title, b.title, StringComparison.Ordinal);
        });
        return list;
    }
}
