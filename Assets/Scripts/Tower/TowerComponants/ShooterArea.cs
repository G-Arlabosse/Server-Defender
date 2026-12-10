using UnityEngine;
using Unity.Collections;

public class ShooterArea : ShooterManager
{


    override protected void _attack()
    {
        foreach(EnemyCore target in towerCore.targets)
        {
            target.TakeDamage(damage);
        }
        
    }
}
