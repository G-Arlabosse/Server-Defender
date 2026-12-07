

using System;
using UnityEngine;

public abstract class ShooterManager : MonoBehaviour
{
    [SerializeField] protected TowerCore towerCore;
    [SerializeField] protected Animator animationTower;
    
    [SerializeField] protected float fireRate = 1;
    protected float reloadTime = 0;
    [SerializeField] protected float dmg = 2;

    abstract protected void _shoot();

    #if UNITY_EDITOR
    [SerializeField] private bool debug = false;
    #endif

    public void Shoot()
    {

    if (animationTower != null)
        animationTower.SetTrigger("Attack");
    _shoot();
    }

    private void Start()
    {
        if (towerCore == null)
            towerCore = GetComponent<TowerCore>();
    }

    void Update()
    {
        #if UNITY_EDITOR
        bool canShoot = (towerCore.GetNmbTarget() != 0 || debug) && reloadTime == 0;
        #else
        bool canShoot = towerCore.GetNmbTarget() != 0 && reloadTime == 0;
        #endif

        if (canShoot)
        {
            print("shoot");
            Shoot();
            reloadTime = fireRate;
        }
        else if (reloadTime != 0)
        {
            reloadTime -= Time.deltaTime;
            reloadTime = Mathf.Max(0, reloadTime);
        }
    }


}