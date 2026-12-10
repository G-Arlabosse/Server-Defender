using UnityEngine;
using Unity.Collections;

public class ShooterArea : ShooterManager
{


    override protected void _attack(EnemyCore target)
    {
        foreach(EnemyCore enemy in towerCore.targets)
        {
            enemy.TakeDamage(damage);
        }
        
    }
}
