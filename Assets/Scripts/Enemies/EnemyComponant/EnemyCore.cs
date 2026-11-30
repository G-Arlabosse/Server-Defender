using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class EnemyCore : MonoBehaviour, IFactoryObject
{

    public int hp = 5;
    private int money = 1;


    [SerializeField] 
    private MovementManager movementManager;
    [SerializeField] 
    private AttackManager attackManager;

    [HideInInspector]
    public Vector3 baseLocation;

    [HideInInspector]
    public bool alive = false;

    public float DistanceToBase()
    {
        return baseLocation == null ? 0 : Vector3.Distance(transform.position, baseLocation);
    }

    private void Start()
    {
        if (movementManager == null)
        {
            movementManager = GetComponent<MovementManager>();

            Assert.IsNotNull(movementManager);
        }

        if (attackManager == null)
        {
            attackManager = GetComponent<AttackManager>();

            Assert.IsNotNull(attackManager);
        }

    }

    public void Deactivate()
    {
        alive = false;
        transform.position = new Vector3(-100,-100,-100);
        movementManager.Clear();
        gameObject.SetActive(false);
    }

    public void Activate(Vector3 position)
    {
        gameObject.SetActive(true);
        alive = true;
        hp = 5;
        transform.position = position;

    }

    public void GoTo(Vector3 destination) {movementManager.GoTo(destination); }


    private void FixedUpdate()
    {
        if (TilesManager.distanceInInt(transform.position, baseLocation) > 1)
            movementManager.FixedMovement();
        else
            attackManager.FixedAttack();
    }

    public delegate void EventHandle(int data);
    public EventHandle OnDeath;
    public void getHit(int dmg)
    {
        
        hp -= dmg;
        print(hp);

        if (hp <= 0)
        {
            OnDeath?.Invoke(money);
            Deactivate();
        }
    }
}
