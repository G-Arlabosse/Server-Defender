using System;
using System.Collections;
using System.Globalization;
using UnityEngine;


// ==========================================================
// STAT MODIFIER NODES
// ==========================================================

public class BigShot_StatModNode : StatModNode
{
    public override string Title => "Big Shot";
    public override object Evaluate(string output, Context c)
    {
        return "damage_Mult_5|attackSpeed_Mult_0.3";
    }
}
public class Gatling_StatModNode : StatModNode
{
    public override string Title => "Gatling";
    public override object Evaluate(string output, Context c)
    {
        return "damage_Mult_0.4|attackSpeed_Mult_3";
    }
}
public class PlusEverything_StatModNode : StatModNode
{
    public override string Title => "Plus Everything";
    public override object Evaluate(string output, Context c)
    {
        return "damage_Add_1|attackSpeed_Add_1|critChance_Add_0.1|critMult_Add_0.5|range_Add_1";
    }
}




// ==========================================================
// ADD-ON NODES (Behavior Add-Ons)
// ==========================================================

public class InstantKill_AddOnNode : AddOnNode
{
    public override string Title => "Instant Kill";

    public override IEnumerator Execute(Context c)
    {
        float act_chance = inputs["activation_chance"].Get<float>(c);
        GameObject target = inputs["target"].Get<GameObject>(c);

        bool activates = UnityEngine.Random.Range(0f, 100f) < act_chance;
        //Debug.Log($"Instant Kill activation chance: {act_chance}%. Random roll: {activates}");
        if (activates && target != null)
        {
            //Debug.Log($"Instant Kill activated on {target.name}!");
            EnemyCore enemy = target.GetComponent<EnemyCore>();
            if (enemy != null)
            {
                GameObject visual = Resources.Load("Prefabs/Visuals/Instakill") as GameObject;
                GameObject.Instantiate(visual, target.transform.position, Quaternion.identity);
                enemy.TakeDamage(enemy.hp);
                //Debug.Log($"Instant Kill worked on {target.name}!");
            }
        }
        yield break;
    }

    public InstantKill_AddOnNode()
    {
        In("target", new GameObject());
        In("activation_chance", 3f);
    }
}