using System;
using System.Collections.Generic;
using UnityEngine;


public class TowerCore : MonoBehaviour, IFactoryObject<TowerType>
{
    [SerializeField] private CapsuleCollider detectionCollider;
    [SerializeField] private DetectionManager detectionManager;

    /// <summary>
    /// The actual target of the tower. Need to be seen and alive.
    /// </summary>
    [HideInInspector]
    public List<EnemyCore> targets = new List<EnemyCore>();
    public void RemoveCloseTargets()
    {
        targets.RemoveAll(x => DistanceWithEnemy(x) > (range + 1f));

    }


    private const float GROUND_HEIGHT = 2;
    private const float FLY_HEIGHT = 8;

    private float _range;
    public float range
    {
        get {return _range;} 
        set {
            _range = value;
            if (detectionCollider != null)
                detectionCollider.radius = value + 0.5f;
        }
    }

    public bool detectsAir
    {
        get {return detectsAir;} 
        set
        {
            detectsAir = value;
            detectionCollider.height = value ? FLY_HEIGHT : GROUND_HEIGHT;
        }
    }

    private void SortTargets()
    {
        targets.Sort((a, b) =>
        {
            float distanceA = a.DistanceToBase();
            float distanceB = b.DistanceToBase();
            return distanceA.CompareTo(distanceB);
        });
    }

    public void Activate(Vector3 position)
    {
        transform.position = position;
        position2D = new Vector2(position.x, position.z);
        gameObject.SetActive(true);
    }

    public void Deactivate()
    {
        gameObject.SetActive(false);
    }

    private float DistanceWithEnemy(EnemyCore target)
    {
        Vector2 position2DTarget = new Vector2(target.transform.position.x, target.transform.position.z);
        return Vector2.Distance(position2D, position2DTarget);
    }

    Vector2 position2D = Vector2.zero;
    public int GetNmbTarget()
    {
        if (targets.Count == 0)
            return 0;

        RemoveCloseTargets();
        return targets.Count;
    }
    public EnemyCore GetOneTarget()
    {
        RemoveCloseTargets();


        if (targets.Count > 0)
        {
            SortTargets();
            return targets[0];
        }
        else
        {
            return null;
        }
    }

    public void AddTarget(EnemyCore target)
    {
        targets.Add(target);
        SortTargets();
    }

    public void RemoveTarget(EnemyCore target)
    {
        targets.Remove(target);
    }

    public void ChangeRange(float new_range)
    {
        range = new_range;
    }
}