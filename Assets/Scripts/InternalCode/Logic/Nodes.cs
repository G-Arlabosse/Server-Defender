using System;
using System.Collections;
using System.Globalization;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

// Entry point: no exec input, the runner starts from its .next
public abstract class EventNode : Node
{
    public override bool HasExecIn => false;
    public abstract string EventName { get; }
    public override string Title => "On Start";

    public override Color HeaderColor => new Color(0.65f, 0.15f, 0.15f);
    public override string Category => "Events";
}

public class StartEventNode : EventNode
{
    public override bool HasExecIn => false;
    public override string Title => "On Start";

    public override string EventName => "On Start";

    public override Color HeaderColor => new Color(0.65f, 0.15f, 0.15f);
    public override string Category => "Events";
}

public class TickEventNode : EventNode
{
    public override bool HasExecIn => false;
    public override string Title => "On Tick";

    public override string EventName => "On Tick";

    public override Color HeaderColor => new Color(0.65f, 0.15f, 0.15f);
    public override string Category => "Events";
}

// Base class for pure value nodes: no exec pins at all
public abstract class ValueNode : Node
{
    public override string Category => "Math";
    public override bool HasExecIn => false;

    public override Color HeaderColor => new Color(0.15f, 0.45f, 0.20f);
    public override string[] ExecOutputs => Array.Empty<string>();
}

public class StatModNode : ValueNode
{
    public override string Category => "Stats";

    public override Color HeaderColor => new Color(0.15f, 0.60f, 0.60f);

    public override (string name, Type type)[] DataOutputs => new[] { ("", typeof(string)) };
}

public class BigShot_StatModNode : StatModNode
{
    public BigShot_StatModNode() { In("stat", ""); In("value", 0f); }
    public override object Evaluate(string output, Context c)
    {
        return "damage_Mult_5|attackSpeed_Mult_0.3";
    }
}

public class StatsNode : Node
{
    private bool statsToUpdate = false;

    public override string Category => "Object";
    public override bool HasExecIn => true;
    public override string[] ExecOutputs => Array.Empty<string>();
    public override Color HeaderColor => new Color(0.15f, 0.60f, 0.30f);
    public StatsNode() { 
        In("modifier1", null);
        In("modifier2", null);
        In("modifier3", null);
    }

    public override IEnumerator Execute(Context c) 
    {
        if (statsToUpdate)
        {
            UpdateStats(c);
            statsToUpdate = false;
        }
        yield break; 
    }

    private static StatsManager GetStatsManager(Context c)
    {
        Debug.Log("Getting StatsManager");
        if (c.stats != null) return c.stats;
        Debug.Log("Getting StatsManager from " + c.target.name);
        var sm = c.target.GetComponent<StatsManager>();
        if (sm == null)
        {
            sm = c.target.AddComponent<StatsManager>();
            Debug.Log("Added StatsManager to " + c.target.name);
        }
        c.stats = sm;
        return sm;
    }

    private static void ParseStatModString(string statMod, StatsManager sm)
    {
        var mods = statMod.Split('|');
        foreach (var mod in mods)
        {
            Debug.Log("Parsing stat mod: " + mod);
            var parts = mod.Split('_');
            if (parts.Length != 3) continue;
            var statName = parts[0];
            var operation = parts[1];
            if (!float.TryParse(parts[2], NumberStyles.Any, CultureInfo.InvariantCulture, out float value)) continue;
            Debug.Log($"Applying stat mod: {statName} {operation} {value}");
            switch (statName)
            {
                case "maxHealth":
                    if (operation == "Add") sm.SetMaxHealth(sm.maxHealth + value);
                    else if (operation == "Mult") sm.SetMaxHealth(sm.maxHealth * value);
                    break;
                case "damage":
                    if (operation == "Add") sm.damage += value;
                    else if (operation == "Mult") sm.damage *= value;
                    break;
                case "speed":
                    if (operation == "Add") sm.speed += value;
                    else if (operation == "Mult") sm.speed *= value;
                    break;
                case "attackSpeed":
                    if (operation == "Add") sm.SetAttackSpeed(sm.attackSpeed + value);
                    else if (operation == "Mult") sm.SetAttackSpeed(sm.attackSpeed * value);
                    break;
                case "critChance":
                    if (operation == "Add") sm.critChance += value;
                    else if (operation == "Mult") sm.critChance *= value;
                    break;
                case "critMult":
                    if (operation == "Add") sm.critMult += value;
                    else if (operation == "Mult") sm.critMult *= value;
                    break;
            }
        }
    }

    public void UpdateStats(Context c)
    {
        Debug.Log("Updating stats for " + c.target.name);
        StatsManager sm = GetStatsManager(c);
        if (sm == null)
        {
            Debug.LogError("StatsManager component is missing on " + c.target.name);
            return;
        }
        ParseStatModString(inputs["modifier1"].Get<string>(c), sm);
        Debug.Log("New attackSpeed "+ sm.attackSpeed);
        sm.changeStats.Invoke();
    }

    public override void PinChanged(string pinName)
    {
        Debug.Log($"Pin '{pinName}' changed on StatsNode. Marking stats to update.");
        statsToUpdate = true;
    }
}


// ---------- ACTION NODES ----------

public class MoveNode : Node
{
    public override string Category => "Actions";

    public override Color HeaderColor => new Color(0.15f, 0.30f, 0.60f);
    public MoveNode() { In("direction", Vector3.forward); In("duration", 1f); }

    public override IEnumerator Execute(Context c)
    {
        var dir = inputs["direction"].Get<Vector3>(c);
        var dur = inputs["duration"].Get<float>(c);
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            c.target.transform.Translate(dir * Time.deltaTime, Space.World);
            yield return null;
        }
    }
}

public class WaitNode : Node
{
    public override string Category => "Flow";
    public override Color HeaderColor => new Color(0.15f, 0.30f, 0.60f);
    public WaitNode() { In("seconds", 1f); }
    public override IEnumerator Execute(Context c)
    {
        yield return new WaitForSeconds(inputs["seconds"].Get<float>(c));
    }
}

public class LogNode : Node
{
    public override string Category => "Debug";
    public override Color HeaderColor => new Color(0.15f, 0.30f, 0.60f);
    public LogNode() { In("message", "Hello"); }
    public override IEnumerator Execute(Context c)
    {
        Debug.Log(inputs["message"].Get<string>(c));
        yield break;
    }
}

public class SetColorNode : Node
{
    public override string Category => "Actions";
    public override Color HeaderColor => new Color(0.15f, 0.30f, 0.60f);
    public SetColorNode() { In("color", Color.white); }
    public override IEnumerator Execute(Context c)
    {
        c.target.GetComponent<Renderer>().material.color = inputs["color"].Get<Color>(c);
        yield break;
    }
}

public class BranchNode : Node
{
    public override string Category => "Flow";
    public override Color HeaderColor => new Color(0.15f, 0.30f, 0.60f);
    public Node nextTrue, nextFalse;
    public BranchNode() { In("condition", false); }

    public override string[] ExecOutputs => new[] { "true", "false" };
    public override Node GetExec(string output) => output == "true" ? nextTrue : nextFalse;
    public override void SetExec(string output, Node target)
    {
        if (output == "true") nextTrue = target; else nextFalse = target;
    }

    public override IEnumerator Execute(Context c)
    {
        var chosen = inputs["condition"].Get<bool>(c) ? nextTrue : nextFalse;
        yield return GraphRunner.RunChain(chosen, c);
    }
}

public class RepeatNode : Node
{
    public override string Category => "Flow";
    public override Color HeaderColor => new Color(0.15f, 0.30f, 0.60f);
    public Node body;
    public RepeatNode() { In("count", 3); }

    public override string[] ExecOutputs => new[] { "body", "next" };
    public override Node GetExec(string output) => output == "body" ? body : next;
    public override void SetExec(string output, Node target)
    {
        if (output == "body") body = target; else next = target;
    }

    public override IEnumerator Execute(Context c)
    {
        int n = inputs["count"].Get<int>(c);
        for (int i = 0; i < n; i++)
            yield return GraphRunner.RunChain(body, c);
    }
}

// ---------- VALUE NODES ----------

public class AddNode : ValueNode
{
    public AddNode() { In("a", 0f); In("b", 0f); }
    public override (string name, Type type)[] DataOutputs => new[] { ("result", typeof(float)) };
    public override object Evaluate(string output, Context c)
        => inputs["a"].Get<float>(c) + inputs["b"].Get<float>(c);
}

public class GreaterNode : ValueNode
{
    public GreaterNode() { In("a", 0f); In("b", 0f); }
    public override (string name, Type type)[] DataOutputs => new[] { ("result", typeof(bool)) };
    public override object Evaluate(string output, Context c)
        => inputs["a"].Get<float>(c) > inputs["b"].Get<float>(c);
}

public class GetPositionNode : ValueNode
{
    public override string Category => "Object";
    public override (string name, Type type)[] DataOutputs => new[]
    {
        ("position", typeof(Vector3)),
        ("x", typeof(float)),
        ("y", typeof(float)),
        ("z", typeof(float)),
    };

    public override object Evaluate(string output, Context c)
    {
        var p = c.target.transform.position;
        switch (output)
        {
            case "x": return p.x;
            case "y": return p.y;
            case "z": return p.z;
            default:  return p;
        }
    }
}
