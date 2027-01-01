using System;
using System.Collections;
using System.Globalization;
using UnityEngine;


// ==========================================================
// EVENT NODES
// ==========================================================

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

public class OnAttackEventNode : EventNode
{
    public override bool HasExecIn => false;
    public override string Title => "On Attack";

    public override string EventName => "On Attack";
    public override bool hideDataInputs => true;

    public override (string name, Type type)[] DataOutputs => new[] { ("target", typeof(GameObject)) };

    public override Color HeaderColor => new Color(0.65f, 0.15f, 0.15f);
    public override string Category => "Events";

    public override object Evaluate(string output, Context c)
        => inputs["target"].Get<GameObject>(c);

    public OnAttackEventNode()
    {
        In("target", new GameObject());
    }

}

public class OnHitTargetEventNode : EventNode
{
    public override bool HasExecIn => false;
    public override string Title => "On Hit Target";

    public override string EventName => "On Hit Target";

    public override (string name, Type type)[] DataOutputs => new[] { ("target", typeof(GameObject)) };

    public override Color HeaderColor => new Color(0.65f, 0.15f, 0.15f);
    public override string Category => "Events";
}
public class OnHitReceivedEventNode : EventNode
{
    public override bool HasExecIn => false;
    public override string Title => "On Hit Received";

    public override string EventName => "On Hit Received";

    public override (string name, Type type)[] DataOutputs => new[] { ("from", typeof(GameObject)) };

    public override Color HeaderColor => new Color(0.65f, 0.15f, 0.15f);
    public override string Category => "Events";
}


// ==========================================================
// BEHAVIOR NODES
// ==========================================================

public class SingleShotBehaviorNode : UniqueNode
{
    public override bool HasExecIn => true;
    public override string Title => "Fire Bullet";

    public override Color HeaderColor => new Color(0.65f, 0.65f, 0.15f);
    public override string Category => "Behaviors";

    //public override object Evaluate(string output, Context c)
    //    => inputs["target"].Get<GameObject>(c);

    public override IEnumerator Execute(Context c)
    {
        if (c.behaviorManager is TowerBehaviorManager tbm)
        {
            GameObject target = inputs["target"].Get<GameObject>(c);
            if (target.TryGetComponent(out EnemyCore enemyCore))
                tbm.ProjectileAttack(enemyCore);
            yield break;
        }
    }

    public SingleShotBehaviorNode()
    {
        In("target", new GameObject());
    }

}

public class AreaAttackBehaviorNode : UniqueNode
{
    public override bool HasExecIn => true;
    public override string Title => "Damage Area";

    public override Color HeaderColor => new Color(0.65f, 0.65f, 0.15f);
    public override string Category => "Behaviors";

    //public override object Evaluate(string output, Context c)
    //    => inputs["target"].Get<GameObject>(c);

    public override IEnumerator Execute(Context c)
    {
        Debug.Log("Executing Area Attack Behavior Node");
        if (c.behaviorManager is TowerBehaviorManager tbm)
        {
            Debug.Log("TowerBehaviorManager found, executing AreaAttack");
            //GameObject target = inputs["target"].Get<GameObject>(c);
            tbm.AreaAttackStart();
            yield break;
        }
    }

}