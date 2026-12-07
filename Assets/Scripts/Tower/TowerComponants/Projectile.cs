using UnityEngine;

public enum ProjectileType {DEFAULT}

public class Projectile : MonoBehaviour, IFactoryObject<ProjectileType>
{
    private float speed = 24;
    private float damage = 1;
    private bool isCrit = false;

    [HideInInspector]
    public EnemyCore target;


    /// <summary>
    /// Move toward the target
    /// </summary>
    private void Update()
    {
        if (target.gameObject.activeSelf)
        {
            transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
        }
        else
        {
            Deactivate();
        }

    }


    /// <summary>
    /// Hit something. 
    /// Act more if the collider is the target intended
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        //print("collide");
        if (other.gameObject.GetComponent<EnemyCore>().Equals(target))
            {
                //print("hit enemy");
                if (target != null)
                    target.TakeDamage(damage);
                Deactivate();
            }
    }

    public void Activate(EnemyCore newTarget, Vector3 position)
    {
        target = newTarget;
        transform.position = position;
        gameObject.SetActive(true);
    }


    public void Deactivate()
    {
        target = null;
        transform.position = new Vector3(-100, -200, -100);
        gameObject.SetActive(false);
    }

    public void Init(float damage, bool isCrit)
    {
        this.damage = damage;
        this.isCrit = isCrit;
    }
}
