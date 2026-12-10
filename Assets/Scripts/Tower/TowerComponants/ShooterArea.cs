using UnityEngine;
using Unity.Collections;
using System.Collections;

public class ShooterArea : ShooterManager
{


    override protected void _attack(EnemyCore target)
    {
        
        //start the attack delay coroutine
        StartCoroutine(attackDelay());
    }

    private IEnumerator attackDelay()
    {
        yield return new WaitForSeconds(0.5f);

        foreach(EnemyCore enemy in towerCore.targets)
        {
            enemy.TakeDamage(damage);
        }
    }
}
