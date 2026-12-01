using System.Collections.Generic;
using System.Linq;
using UnityEditor.PackageManager;
using UnityEngine;

public class MapEventNode
{
    public Event nodeEvent;
    public MapEventType eventType;
    public List<MapEventNode> parents = new List<MapEventNode>();
    public List<MapEventNode> childs = new List<MapEventNode>();
  
}

public class EventMap : MonoBehaviour
{
    [SerializeField] private int floorsToGenerate = 3; //nb of floors on the map
    [SerializeField] private int nbLevelsPerFloor = 5;
    [SerializeField] private int minimumStartLevel = 2;
    [SerializeField] private MapEventNode startEvent;

    private int currentFloor = 0;
    private MapEventNode currentEventNode;
    
    
    private Dictionary<int, List<MapEventNode>> eventMap = new Dictionary<int, List<MapEventNode>>();
    
    public void GenerateEventMap()
    {
        Debug.Log("début génération event map");
        GenerateEmptyFloors();
        ConnectNodes();
        RemoveParentlessNodes();
        AttributeEvent();
        CreateEvent();
        Debug.Log(eventMap);
        currentEventNode = eventMap[0].FirstOrDefault();
    }

    public Event GetCurrentEvent()
    {
        return currentEventNode.nodeEvent;
    }

    public List<MapEventNode> GetNextNodes()
    {
        return currentEventNode.childs;
    }
    
    public bool GoToNextLevel(MapEventNode eventNode)
    {
        if (!currentEventNode.childs.Contains(eventNode))
            return false;
        
        currentEventNode = eventNode;
        currentFloor++;
        return true;

    } 

    private void GenerateEmptyFloors()
    {
        eventMap.Add(0, new List<MapEventNode>() { startEvent });
        for (int i = 1; i <= floorsToGenerate ; i++)
        {
            List<MapEventNode> events = new List<MapEventNode>();
            for (int j = 0; j < nbLevelsPerFloor; j++)
            {
                events.Add(new MapEventNode());
            }
            eventMap.Add(i, events);
        }
    }

    private void ConnectNodes()
    {
        //each start will lead a path
        int nbPaths = UnityEngine.Random.Range(minimumStartLevel, nbLevelsPerFloor - 1);
        List<MapEventNode> starts = new List<MapEventNode>();
        while (starts.Count < nbPaths)
        {
            var start = eventMap[0].ElementAt(UnityEngine.Random.Range(0, eventMap[0].Count));
            if (!starts.Contains(start))
            {
                starts.Add(start);
            }
        }
        starts = starts.OrderBy(p => eventMap[0].IndexOf(p)).ToList();

        //path creation
        foreach(var start in starts)
        {
            start.parents.Add(startEvent);
            startEvent.childs.Add(start);
            MapEventNode currentNode = start;
            for (int i = 1; i < floorsToGenerate; i++ )
            {
                int child = 0;
                int j = eventMap[i - 1].IndexOf(currentNode);
                if ((eventMap[i].ElementAt(j).parents.Count != 0 && j + 1 < nbLevelsPerFloor) || j == 0)
                {
                    child = Random.Range(0, 1);
                } else if (j + 1 < nbLevelsPerFloor)
                {
                    child = Random.Range(-1, 1);
                }
                currentNode.childs.Add(eventMap[i].ElementAt(j+ child));
                eventMap[i].ElementAt(j + child).parents.Add(currentNode);
            }
        }
    }

    private void RemoveParentlessNodes()
    {
        foreach(var (key, value) in eventMap.ToList())
        {
            foreach(var ev in value)
            {
                if (ev.parents.Count == 0)
                {
                    value.Remove(ev);
                }
            }
            Debug.Log(eventMap[key].Count);
        }
    }

    private void AttributeEvent()
    {
        //pour l'instant ne met que des battles
        foreach(var (key, value) in eventMap.ToList())
        {
            foreach(var ev in value)
            {
                ev.eventType = key == 0 ? MapEventType.BATTLE : (MapEventType)Random.Range(0, 1);
            }
        }
    }

    private void CreateEvent()
    {
        foreach(var(key, value) in eventMap.ToList())
        {
            int lv = LevelManager.Instance.currentLevelID + key;
            foreach(var ev in value)
            {
                ev.nodeEvent = EventGenerator.GenerateEvent(ev.eventType, lv);
            }
        }
    }



}
