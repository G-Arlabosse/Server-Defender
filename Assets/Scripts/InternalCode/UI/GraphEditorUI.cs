using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

// Click an object in the scene -> a side panel opens with that object's blueprint.
[RequireComponent(typeof(UIDocument))]
public class GraphEditorUI : MonoBehaviour
{
    public static GraphEditorUI Instance { get; private set; }

    public enum Side { Right, Left }
    public enum Mode { None, Dragging, Resizing }

    [Header("Selection")]
    [Tooltip("Camera used to pick objects. Empty = Camera.main")]
    public Camera cam;
    [Tooltip("Clicking an object without a BlueprintGraph gives it one. Off = only objects that already have the component are clickable.")]
    public bool autoAddGraph = false;

    [Header("Saving")]
    [Tooltip("Load blueprints.json when the game starts")]
    public bool autoLoadOnStart = true;
    [Tooltip("Save when the game quits or is paused (mobile)")]
    public bool autoSaveOnQuit = true;
    [Tooltip("Save whenever the side panel is closed")]
    public bool autoSaveOnClose = true;

    [Header("Panel")]
    public Side side = Side.Right;
    //[Range(0.25f, 0.9f)] public float width = 0.4f;
    //[Range(0.25f, 0.9f)] public float height = 0.75f;
    public Vector2 basePosition = Vector2.zero;
    private const float minWidth = 320f;
    private const float minHeight = 240f;
    [Range(minWidth, 1000f)]    public float width = 800f;
    [Range(minHeight, 1000f)]   public float height = 600f;
    [Range(0.2f, 1f)]           public float opacity = 0.7f;

    [Header("Text (optional)")]
    [Tooltip("Best option: an SDF Font Asset (Assets > Create > Text > Font Asset).")]
    public FontAsset fontAsset;
    [Tooltip("Or a plain .ttf/.otf. An SDF version is generated at startup. Empty = Unity's built-in font.")]
    public Font font;

    VisualElement root, panel, viewHost;
    public VisualElement catcher;           // Catcher for UI clicks
    Label title;                            // Title for the window

    StatsManager currentStats;              // The set of stats that should currently be displayed  
    Dictionary<string, Label> statsLabels;  // Labels for displaying stats. They need to be accessible from the outside so they are public
    bool isOpen;
    BlueprintGraph current;
    readonly Dictionary<BlueprintGraph, BlueprintView> views = new();

    // Panel movements
    private Mode currentMode = Mode.None;
    // Moving the panel around
    private Vector3 grabOffset;

    // Resizing the panel
    private Vector3 resizeStartPos;
    private Vector2 resizeStartSize;


    private void Awake()
    {
        Instance = this;
    }

    void OnEnable()
    {
        //Debug.Log("GraphEditorUI OnEnable");
        root = GetComponent<UIDocument>().rootVisualElement;
        root.Clear();
        views.Clear();
        isOpen = false;

        var sdf = GetSdfFont();
        if (sdf != null) root.style.unityFontDefinition = FontDefinition.FromSDFFont(sdf);

        // 1) Invisible full-screen layer behind everything: receives clicks that hit the "world"
        catcher = new VisualElement();
        catcher.StretchToParentSize();
        catcher.RegisterCallback<PointerDownEvent>(OnWorldClick);
        root.Add(catcher);

        // 2) Small top bar
        //var bar = new VisualElement();
        //bar.style.position = Position.Absolute;
        //bar.style.top = 8;
        //if (side == Side.Right) bar.style.left = 8; else bar.style.right = 8;
        //bar.style.flexDirection = FlexDirection.Row;
        //bar.style.alignItems = Align.Center;
        //bar.Add(new Button(RunAll) { text = "Run All" });
        //bar.Add(new Button(StopAll) { text = "Stop All" });
        //bar.Add(new Button(SaveNow) { text = "Save" });
        //bar.Add(new Button(LoadNow) { text = "Load" });
        //var hint = new Label("Click an object to edit its blueprint");
        //hint.style.color = new Color(1, 1, 1, 0.7f);
        //hint.style.marginLeft = 8;
        //bar.Add(hint);
        //root.Add(bar);

        // 3) The code window (above the catcher, so clicks inside it never reach the world)
        panel = new VisualElement();
        panel.style.position = Position.Absolute;
        panel.style.top = basePosition.y;
        panel.style.left = basePosition.x;
        panel.style.width = width;
        panel.style.height = height;


        panel.style.backgroundColor = new Color(0.05f, 0.05f, 0.07f, opacity);
        UIUtil.Border(panel, 3, new Color(0.0f, 0.0f, 0.0f, 0.8f));
        panel.style.display = DisplayStyle.None;

        // The top bar of the code window
        var header = new VisualElement();
        header.style.flexDirection = FlexDirection.Row;
        header.style.justifyContent = Justify.SpaceBetween;
        header.style.alignItems = Align.Center;
        header.style.backgroundColor = new Color(0f, 0f, 0f, 0.35f);
        header.style.borderBottomWidth = 3;
        header.style.borderBottomColor = new Color(0.0f, 0.0f, 0.0f, 0.8f);
        UIUtil.Pad(header, 10, 6);
        // Callback for dragging the panel
        header.RegisterCallback<PointerDownEvent>(e => OnPointerDown(e, Mode.Dragging));

        title = new Label();
        title.style.color = Color.white;
        title.style.unityFontStyleAndWeight = FontStyle.Bold;
        header.Add(title);
        header.Add(new Button(Close) { text = "X" });
        panel.Add(header);

        var panelSplitter = new VisualElement();
        panelSplitter.style.flexDirection = FlexDirection.Row;
        panelSplitter.style.flexGrow = 1;
        panelSplitter.style.minHeight = 0;

        // The side section of the code window that shows statistics
        var statSection = new VisualElement();
        statSection.style.flexDirection = FlexDirection.Column;
        statSection.style.justifyContent = Justify.SpaceBetween;
        statSection.style.alignItems = Align.Center;
        statSection.style.flexGrow = 0.3f;
        statSection.style.maxWidth = 200f;
        statSection.style.minHeight = 100f;
        statSection.style.borderRightWidth = 3;
        statSection.style.borderRightColor = new Color(0.0f, 0.0f, 0.0f, 0.8f);
        UIUtil.Pad(statSection, 10, 6);

        statsLabels = new Dictionary<string, Label>();
        string[] shownStats = {"damage", "attack_speed", "crit", "range"};
        foreach (string s in shownStats)
        {
            statsLabels[s] = new Label(s+" = ...");
            statsLabels[s].style.color = Color.white;
            statsLabels[s].style.fontSize = 12;
            statSection.Add(statsLabels[s]);
        }

        panelSplitter.Add(statSection);

        viewHost = new VisualElement();
        viewHost.style.flexGrow = 1;
        viewHost.style.minHeight = 0;
        panelSplitter.Add(viewHost);

        panel.Add(panelSplitter);

        var resizeGrab = new VisualElement();
        resizeGrab.style.bottom = 0;
        resizeGrab.style.right = 0;
        resizeGrab.style.width = 16;
        resizeGrab.style.height = 16;
        resizeGrab.style.position = Position.Absolute;
        resizeGrab.style.backgroundColor = new Color(1f, 1f, 1f, 0.15f);
        resizeGrab.RegisterCallback<PointerDownEvent>(e => OnPointerDown(e, Mode.Resizing));
        panel.Add(resizeGrab);


        root.Add(panel);

        // Callbacks for dragging the panel
        root.RegisterCallback<PointerMoveEvent>(OnPointerMove);
        root.RegisterCallback<PointerUpEvent>(OnPointerUp);
    }

    void Start()
    {
        if (autoLoadOnStart) LoadNow();
    }

    void OnApplicationQuit()
    {
        if (autoSaveOnQuit) BlueprintSaveSystem.SaveAll();
    }

    void OnApplicationPause(bool paused)
    {
        if (paused && autoSaveOnQuit) BlueprintSaveSystem.SaveAll();
    }

    void Update()
    {
        // the selected object was destroyed while its panel was open
        if (isOpen && current == null) Close();
    }

    void UpdateStatLabels()
    {
        if (currentStats == null) return;

        statsLabels["damage"].text = "damage = " + currentStats.stats.damage.ToString();
        statsLabels["attack_speed"].text = "attack_speed = " + currentStats.stats.attackSpeed.ToString();
        statsLabels["crit"].text = "crit = " + (currentStats.stats.critChance * 100).ToString() + "% | x" + currentStats.stats.critMult.ToString();
        statsLabels["range"].text = "range = " + currentStats.stats.damage.ToString();
    }

    // ---------- selection ----------

    void OnWorldClick(PointerDownEvent e)
    {
        Debug.Log($"World click at {e.position} (button {e.button})");
        if (e.button != 0) return;
        var graph = PickGraph(e.position);
        if (graph != null) Open(graph); 
        //else Close();
    }

    public bool IsPointerOverUI(Vector2 screenPos)
    {
        //Debug.Log($"IsPointerOverUI at {screenPos}");
        if (root == null || root.panel == null) return false;

        var p = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(screenPos.x, Screen.height - screenPos.y));
        
        var hit = root.panel.Pick(p);
        return hit != null && hit != catcher && hit != root;
    }

    BlueprintGraph PickGraph(Vector2 panelPos)
    {
        var c = cam != null ? cam : Camera.main;
        if (c == null) { Debug.LogWarning("GraphEditorUI: no camera (tag one MainCamera or assign Cam)."); return null; }

        // UI Toolkit coordinates (top-left origin, panel units) -> screen pixels (bottom-left origin)
        Vector2 size = root.panel.visualTree.layout.size;
        var screen = new Vector2(panelPos.x * Screen.width / size.x,
                                 Screen.height - panelPos.y * Screen.height / size.y);
        var ray = c.ScreenPointToRay(screen);

        GameObject go = null;
        if (Physics.Raycast(ray, out var hit)) go = hit.collider.gameObject;
        else
        {
            var hit2d = Physics2D.GetRayIntersection(ray);
            if (hit2d.collider != null) go = hit2d.collider.gameObject;
        }
        if (go == null) return null;

        var tower = go.GetComponentInParent<TowerCore>();    // or whatever sits on the tower root
        if (tower == null) return null;                      // not a tower: not editable
        currentStats = go.GetComponentInParent<StatsManager>();
        if (currentStats == null)
        {
            Debug.Log("no stats manager");
            return null;
        }
        currentStats.changeStats.AddListener(UpdateStatLabels);
        UpdateStatLabels();

        var graph = tower.GetComponent<BlueprintGraph>();
        //var graph = go.GetComponentInParent<BlueprintGraph>();
        if (graph == null && autoAddGraph) graph = go.AddComponent<BlueprintGraph>();
        //Debug.Log($"Click hit '{go.name}' -> graph on '{graph?.name}' (id {graph?.GetInstanceID()})", graph);
        Debug.Log($"Ray hit '{go.name}' (root '{go.transform.root.name}') -> graph on '{graph?.name}' #{graph?.GetInstanceID()}", go);
        return graph;
    }

    // ---------- panel ----------

    void Open(BlueprintGraph g)
    {
        Debug.Log($"Open graph '{g.name}' #{g.GetInstanceID()}");
        // forget views of objects that no longer exist
        foreach (var dead in views.Keys.Where(k => k == null).ToList())
        {
            views[dead].RemoveFromHierarchy();
            views.Remove(dead);
        }

        // hide the previous object's blueprint
        foreach (var v in views.Values) v.style.display = DisplayStyle.None;
        current = g;

        // one cached view per object: its pan/zoom is remembered when you switch back
        if (!views.TryGetValue(g, out var view))
        {
            view = new BlueprintView(g.nodes);
            view.style.flexGrow = 1;
            view.style.backgroundColor = Color.clear;   // the panel provides the see-through background
            view.RunRequested += g.Run;
            view.StopRequested += g.Stop;
            viewHost.Add(view);
            view.Rebuild();
            views[g] = view;
        }
        view.style.display = DisplayStyle.Flex;

        title.text = g.name + "  -  Blueprint";
        panel.style.display = DisplayStyle.Flex;
        isOpen = true;
    }

    void Close()
    {
        if (!isOpen) return;
        if (autoSaveOnClose) BlueprintSaveSystem.SaveAll();
        panel.style.display = DisplayStyle.None;
        isOpen = false;
        current = null;
    }

    void RunAll()  { foreach (var g in BlueprintGraph.All.ToArray()) g.Run(); }
    void StopAll() { foreach (var g in BlueprintGraph.All.ToArray()) g.Stop(); }

    void SaveNow() => BlueprintSaveSystem.SaveAll();

    void LoadNow()
    {
        BlueprintSaveSystem.LoadAll();
        foreach (var v in views.Values) v.Rebuild();   // redraw panels whose graphs were just replaced
    }

    // ---------- crisp text ----------

    FontAsset GetSdfFont()
    {
        if (fontAsset != null) return fontAsset;

        var source = font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (source == null) source = Resources.GetBuiltinResource<Font>("Arial.ttf");   // older Unity versions
        if (source == null) return null;

        return FontAsset.CreateFontAsset(source, 64, 8, GlyphRenderMode.SDFAA,
                                         1024, 1024, AtlasPopulationMode.Dynamic, true);
    }

    public void OnPointerDown(PointerDownEvent e, Mode newMode)
    {
        //print("Down");

        if (e.button == 0)
        {
            grabOffset = panel.WorldToLocal(e.position);
            currentMode = newMode;
            if (currentMode == Mode.Resizing)
            {
                resizeStartPos = e.position;
                resizeStartSize = new Vector2(panel.resolvedStyle.width, panel.resolvedStyle.height);
            }
        }
    }

    void OnPointerMove(PointerMoveEvent e)
    {
        //print("Move");

        if (currentMode == Mode.Dragging)
        {
            Vector3 newPos = e.position - grabOffset;
            panel.style.left = newPos.x;
            panel.style.top = newPos.y;
        }
        if (currentMode == Mode.Resizing)
        {
            panel.style.width = Mathf.Max(resizeStartSize.x + (e.position.x - resizeStartPos.x), minWidth);
            panel.style.height = Mathf.Max(resizeStartSize.y + (e.position.y - resizeStartPos.y), minHeight);
        }
    }

    void OnPointerUp(PointerUpEvent e)
    {
        //print("Up");

        currentMode = Mode.None;
    }
}
