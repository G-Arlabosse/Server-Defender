using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class UIPickDebugger : MonoBehaviour
{
    VisualElement root;
    readonly List<VisualElement> picked = new();

    void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        // TrickleDown so we see the event before any child can stop it
        root.RegisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
    }

    void OnDisable()
    {
        root?.UnregisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
    }

    void OnPointerDown(PointerDownEvent evt)
    {
        //Debug.Log($"[PointerDown] target: {Describe(evt.target as VisualElement)}");
        LogStack(evt.position);

        var capturing = root.panel.GetCapturingElement(evt.pointerId) as VisualElement;
        if (capturing != null)
            Debug.LogWarning($"Pointer is captured by: {Describe(capturing)}");
    }

    // Fallback: works even if PointerDownEvent never reaches this panel
    void Update()
    {
        if (root?.panel == null || !Input.GetMouseButtonDown(0)) return;

        var screen = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
        var panelPos = RuntimePanelUtils.ScreenToPanel(root.panel, screen);
        //Debug.Log("[Polling click]");
        LogStack(panelPos);
    }

    void LogStack(Vector2 panelPos)
    {
        picked.Clear();
        root.panel.PickAll(panelPos, picked);   // all pickable elements under the pointer
        var top = root.panel.Pick(panelPos);

        //Debug.Log($"Top element: {Describe(top)}");
        //foreach (var ve in picked)
        //    Debug.Log($"   under pointer: {Describe(ve)}");
    }

    static string Describe(VisualElement ve)
    {
        if (ve == null) return "null";
        return $"{ve.GetType().Name} name='{ve.name}' classes=[{string.Join(",", ve.GetClasses())}] " +
               $"pickingMode={ve.pickingMode} worldBound={ve.worldBound}";
    }
}