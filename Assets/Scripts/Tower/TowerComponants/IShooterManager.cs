

using System;
using UnityEngine;

public abstract class IShooterManager
{
    [SerializeField] private TowerCore towerCore;
    [SerializeField] private Animator animator;
    



    abstract public void shoot();


}