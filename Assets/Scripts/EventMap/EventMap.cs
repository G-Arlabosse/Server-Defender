using System.Collections.Generic;
using UnityEngine;

public class EventNode
{
    public Event eventType;
    public int parent;
    public int child;

}

public class EventMap : MonoBehaviour
{
    [SerializeField] private int levelsToGenerate = 3;
    [SerializeField] private Event startEvent;

    private Dictionary<int, List<EventNode>> eventMap = new Dictionary<int, List<EventNode>>();

}
