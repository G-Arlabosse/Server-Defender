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

    public int floor;
    public int index;
  
}

public class EventMap : MonoBehaviour
{
    [SerializeField] private int floorsToGenerate = 3; //nb of floors on the map
    [SerializeField] private int nbLevelsPerFloor = 5;
    [SerializeField] private int minimumStartLevel = 2;
    [SerializeField] private MapEventType startEventType;

    private MapEventNode startEvent;

    private int currentFloor = 0;
    private MapEventNode currentEventNode;


    private List<MapEventNode> eventMap = new List<MapEventNode>();

    private void OnValidate()
    {
        startEvent = new MapEventNode { eventType = startEventType, floor = 0, index = 0 };

    }
    private void Awake()
    {
        startEvent = new MapEventNode { eventType = startEventType, floor = 0, index = 0 };
    }
    public void GenerateEventMap()
    {
        Debug.Log("début génération event map");
        GenerateEmptyFloors();
        ConnectNodes();
        RemoveParentlessNodes();
        AttributeEvent();
        CreateEvent();
        currentEventNode = eventMap.Where(p=>p.floor ==0).First();
        
    }

    public Event GetCurrentEvent()
    {
        return currentEventNode.nodeEvent;
    }

    public List<MapEventNode> GetNextNodes()
    {
        Debug.Log(currentEventNode.childs.Count);
        if (currentEventNode.childs.Count>0)
            return currentEventNode.childs;
        Debug.Log("generating new event map");
        startEvent = currentEventNode;
        startEvent.floor = 0;
        eventMap = new List<MapEventNode>();
        GenerateEventMap();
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
        eventMap.Add(startEvent);
        for (int i = 1; i <= floorsToGenerate ; i++)
        {
            for (int j = 0; j < nbLevelsPerFloor; j++)
            {
                eventMap.Add(new MapEventNode { floor = i, index = j });
            }
        }
    }

    private void ConnectNodes()
    {
        //each start will lead a path
        int nbPaths = Random.Range(minimumStartLevel, nbLevelsPerFloor);
        List<int> starts = new List<int>();
        int security = 0;
        while (starts.Count < nbPaths && security < 10)
        {
            var start = Random.Range(0, nbLevelsPerFloor);
            if (!starts.Contains(start))
            {
                starts.Add(start);
            }
            security++;
        }


        //path creation
        foreach(var start in starts)
        {   

            //start.parents.Add(startEvent);
            //startEvent.childs.Add(start);

            MapEventNode currentNode = eventMap.Where(p=>p.floor == 1 && p.index == start).First();
            startEvent.childs.Add(currentNode);
            currentNode.parents.Add(startEvent);
            for (int i = 1; i < floorsToGenerate; i++ )
            {
                List<MapEventNode> currentFloor = eventMap.Where(p => p.floor == i).OrderBy(p=>p.index).ToList();
                int child = 0;
                int j = currentNode.index;
                int k = Random.Range(-1, 2);
                child = Mathf.Clamp(j + k, 0, currentFloor.Count-1);
                MapEventNode nextNode = eventMap.Where(p => p.floor == i + 1 && p.index == child).First();
                if (!currentNode.childs.Contains(nextNode))
                    currentNode.childs.Add(nextNode);
                if (!nextNode.parents.Contains(currentNode))
                    nextNode.parents.Add(currentNode);
                currentNode = nextNode;
            }
        }
    }

    private void RemoveParentlessNodes()
    {
        foreach(var ev in eventMap.ToList())
        {
            if (ev.parents.Count == 0 && ev.floor > 0)
            {
                eventMap.Remove(ev);
            }
        }
    }

    private void AttributeEvent()
    {
        //pour l'instant ne met que des battles
        foreach(var ev in eventMap.ToList())
        {
            
            ev.eventType = ev.index % 2 == 0 ? MapEventType.BATTLE : MapEventType.HARD_BATTLE;
            
        }
    }

    private void CreateEvent()
    {
        foreach(var ev in eventMap.ToList())
        {
            int lv = LevelManager.Instance.currentLevelID + ev.floor;
           
            ev.nodeEvent = EventGenerator.GenerateEvent(ev.eventType, lv);
            
        }
    }



}
