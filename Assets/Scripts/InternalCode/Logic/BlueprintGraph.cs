using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Put this on any object that should have its own blueprint.
// (GraphEditorUI can add it automatically the first time you click an object.)
public class BlueprintGraph : MonoBehaviour
{
    // Every active graph, so "Run All" / "Stop All" can reach them
    public static readonly List<BlueprintGraph> All = new();

    // This object's own nodes. The editor panel edits this list directly
    public readonly List<Node> nodes = new();

    // Running coroutines for event nodes, so we don't start the same event twice on the same object
    readonly Dictionary<Node, Coroutine> running = new();

    [Tooltip("Stable ID used in the save file. Generated when you add the component in the editor. " +
             "Empty (e.g. added at runtime) = the object's hierarchy path is used instead.")]
    public string saveId;

    public TowerType towerType; // The type of tower this graph is associated with (if applicable)

    public string SaveKey => string.IsNullOrEmpty(saveId) ? ObjectPath.Of(gameObject) : saveId;

    void Reset() => saveId = System.Guid.NewGuid().ToString("N");   // called when added in the editor

    [ContextMenu("Regenerate Save ID")]   // use this after duplicating an object
    void RegenerateSaveId() => saveId = System.Guid.NewGuid().ToString("N");

    [ContextMenu("Debug IDs")]
    void DebugIds()
    {
        Debug.Log($"{name}: component #{GetInstanceID()}, list #{RuntimeHelpers.GetHashCode(nodes)}, " +
                  "nodes: " + string.Join(", ", nodes.Select(n => RuntimeHelpers.GetHashCode(n))));
    }

    // For putting this graph inside your own save system
    public string ToJson() => BlueprintSerializer.ToJson(nodes);
    public bool FromJson(string json) { Stop(); return BlueprintSerializer.FromJson(json, nodes); }

    Vector3 startPos;
    Quaternion startRot;

    void Awake()
    {
        startPos = transform.position;
        startRot = transform.rotation;
        nodes.Add(new TickEventNode { position = new Vector2(0, 0), isHidden = true });   // every new graph starts with an entry point
        nodes.Add(new StatsNode { position = new Vector2(180, 20) });   // and a stats node for convenience
        nodes[0].next = nodes[1]; // Link the tick event to stats for auto-updates
        nodes.Add(new OnAttackEventNode { position = new Vector2(180, 140) });
        nodes.Add(new OnHitTargetEventNode { position = new Vector2(420, 20) });
        
        switch (towerType)
        {
            case TowerType.SHOT:
                nodes.Add(new SingleShotBehaviorNode { position = new Vector2(420, 140) });
                nodes[2].next = nodes[4];
                nodes[4].inputs["target"].sourceNode = nodes[2];
                nodes[4].inputs["target"].sourceOutput = "target";
                break;
            case TowerType.STOMP:
                nodes.Add(new AreaAttackBehaviorNode { position = new Vector2(420, 140) });
                nodes[2].next = nodes[4];
                break;
        }
        
    }

    void OnEnable()  => All.Add(this);
    void OnDisable() => All.Remove(this);

    public void Run()
    {
        Stop();
        transform.SetPositionAndRotation(startPos, startRot);   // each run starts from the same pose

        // The coroutines run on THIS component, so every object's graph runs independently
        var ctx = new Context { target = gameObject };
        foreach (var start in nodes.OfType<StartEventNode>())
            StartCoroutine(GraphRunner.RunChain(start.next, ctx));
    }

    private void Update()
    {
        var ctx = new Context        { target = gameObject };
        foreach (var tick in nodes.OfType<TickEventNode>())
            StartCoroutine(GraphRunner.RunChain(tick.next, ctx));
    }

    public void Stop() => StopAllCoroutines();

    public void SetSaveID(string id) => saveId = id;

    // Fire an event by name. If the same event is already running, it won't start again.
    public void Fire(string eventName, Context ctx)
    {
        foreach (var n in nodes)
            if (n is EventNode e && e.EventName == eventName && !running.ContainsKey(n))
                running[n] = StartCoroutine(RunEvent(e, ctx));
    }

    public void FireWithGameObject(string eventName, Context ctx, GameObject target)
    {
        foreach (var n in nodes)
            if (n is EventNode e && e.EventName == eventName && !running.ContainsKey(n))
            {
                // Check for an Output pin with GameObject type and set it to the target GameObject
                if (e.inputs.TryGetValue("target", out var pin) && pin.type == typeof(GameObject))
                {
                    pin.defaultValue = target;
                }

                running[n] = StartCoroutine(RunEvent(e, ctx));
            }
    }

    // Run an event node, then remove it from the running list when done
    IEnumerator RunEvent(EventNode e, Context ctx)
    {
        yield return GraphRunner.RunChain(e.next, ctx);
        running.Remove(e);
    }
}
