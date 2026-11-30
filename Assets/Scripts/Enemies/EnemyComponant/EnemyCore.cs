using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public delegate void EventHandle(int data);

public class EnemyCore : MonoBehaviour, IFactoryObject
{
    [SerializeField] 
    private float hpMax = 5;
    public float hp = 5;
    private int money = 1;


    [SerializeField] 
    private MovementManager movementManager;
    [SerializeField] 
    private AttackManager attackManager;
    [SerializeField]
    private EnemyVisualManager visualManager;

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

        if (visualManager == null)
        {
            visualManager = GetComponent<EnemyVisualManager>();
        }

        if (visualManager != null)
            visualManager.UpdateColor(hp,hpMax);
    }

    public void Deactivate()
    {
        OnDeath = null;
        alive = false;
        transform.position = new Vector3(-100,-100,-100);
        movementManager.Clear();
        gameObject.SetActive(false);
    }

    public void Activate(Vector3 position)
    {
        gameObject.SetActive(true);
        alive = true;
        hp = hpMax;
        transform.position = position;

        if (visualManager != null)
            visualManager.UpdateColor(hp,hpMax);

    }

    public void GoTo(Vector3 destination) {movementManager.GoTo(destination); }


    private void FixedUpdate()
    {
        if (TilesManager.distanceInInt(transform.position, baseLocation) > 1)
            movementManager.FixedMovement();
        else
            attackManager.FixedAttack();
    }

    public EventHandle OnDeath;
    public void TakeDamage(float dmg)
    {
        
        hp -= dmg;
        if (visualManager != null)
            visualManager.UpdateColor(hp,hpMax);

        if (hp <= 0)
        {
            OnDeath?.Invoke(money);
            Deactivate();
        }
    }
}
