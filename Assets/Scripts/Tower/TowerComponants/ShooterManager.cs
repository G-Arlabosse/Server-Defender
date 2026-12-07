

using System;
using UnityEngine;

public abstract class ShooterManager : MonoBehaviour
{
    [SerializeField] protected TowerCore towerCore;
    [SerializeField] protected Animation animationShoot;
    
    protected float fireRate = 1;
    protected float reloadTime = 0;
    protected float dmg = 2;

    abstract protected void _shoot();

    

    public void Shoot()
    {
        if (animationShoot.clip != null)
        {
            animationShoot.Play();
        }

        _shoot();
    }

    private void Start()
    {
        if (towerCore == null)
            towerCore = GetComponent<TowerCore>();
    }

    void Update()
    {
        if (towerCore.GetNmbTarget() != 0 && reloadTime == 0)
        {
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