using UnityEngine;

public enum ProjectileType {DEFAULT}

public class Projectile : MonoBehaviour, IFactoryObject<ProjectileType>
{
    private float speed = 48;
    private float damage = 1;
    private float force = 4f;
    private bool isCrit = false;

    [HideInInspector]
    public EnemyCore target;
    private Vector3 normalDirection;


    /// <summary>
    /// Move toward the target
    /// </summary>
    private void Update()
    {
        if (target == null)
        {
            Deactivate();
            return;
        }
        else if (target.gameObject.activeSelf)
        {
            transform.Translate(normalDirection * speed * Time.deltaTime);

            if (transform.position.y < -5 || transform.position.y > 20)
            {
                Deactivate();
            }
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
        if (other.gameObject.GetComponent<EnemyCore>().Equals(target))
            {
                if (target != null)
                {
                    if (force > 0)
                    {
                        target.TakeDamage(damage, normalDirection, force);
                    }
                    else
                    {
                        target.TakeDamage(damage);
                    }
                }
                Deactivate();
            }
    }

    public void Activate(EnemyCore newTarget, Vector3 position)
    {
        target = newTarget;
        transform.position = position;
        normalDirection = (newTarget.transform.position - position ).normalized;
        gameObject.SetActive(true);
    }


    public void Deactivate()
    {
        target = null;
        transform.position = new Vector3(-100, -200, -100);
        gameObject.SetActive(false);
    }

    public void Init(float damage, bool isCrit, float force)
    {
        this.damage = damage;
        this.isCrit = isCrit;
        this.force = force;
    }
}
