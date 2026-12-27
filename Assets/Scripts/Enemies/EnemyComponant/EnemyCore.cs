using UnityEngine;



public enum EnemyType { Melee, Flying, Ranged }
public class EnemyCore : MonoBehaviour, IFactoryObject<EnemyType>
{
    

    [SerializeField] 
    private float hpMax = 5;
    public float hp = 5;
    private int money = 1;
    private float speed;

    public EnemyType type = EnemyType.Melee;


    [SerializeField] 
    private AttackManager attackManager;
    [SerializeField] private HitManager hitManager;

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

        if (attackManager == null)
        {
            attackManager = GetComponent<AttackManager>();
            hitManager = GetComponent<HitManager>();

            //Assert.IsNotNull(attackManager);
        }

    }

    public void Deactivate()
    {
        OnDeath = null;
        transform.position = new Vector3(-100,-100,-100);
        gameObject.SetActive(false);
    }

    public void Activate(Vector3 position)
    {
        gameObject.SetActive(true);
        alive = true;
        hp = hpMax;
        transform.position = position;


    }

    private void FixedUpdate()
    {
        attackManager.FixedAttack();
    }

    public EventHandle OnDeath;
    public void TakeDamage(float dmg, Vector3 direction, float force = 0f)
    {
        hp -= dmg;
        if (force > 0)
        {
            hitManager.Push(direction, force);
        }

        if (hp <= 0)
        {
            alive = false;
            OnDeath?.Invoke(money);
            Deactivate();
        }
    }
    public void TakeDamage(float dmg) 
    { 
        TakeDamage(dmg, Vector3.zero, 0f); 
    }

    //Silly Silly Mounir. A RETIRER APRES QUE CA MARCHE !!!
    public void Move(Vector3 direction)
    {
        //on va voir plus tard pour un mvt cool
        Vector3 velocity = Vector3.zero;
        //TODO : A changer pour faire un truc plus clean avec maxForce
        speed = 3f;      
        //const float maxForce = 10f;  

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.0001f)
        {
            
            Vector3 desiredVelocity = direction.normalized * speed;
            /*
            Vector3 steering = desiredVelocity - velocity;
            steering = Vector3.ClampMagnitude(steering, maxForce);

            velocity += steering;
            */
    
            velocity = desiredVelocity;
            velocity.y = 0f;

            transform.position += velocity * Time.fixedDeltaTime;
            transform.rotation = Quaternion.LookRotation(velocity) * Quaternion.Euler(0f, -90f, 0f);
            
            //Debug.Log("Desired Velocity: " + desiredVelocity);
        }
        else
        {
            velocity = Vector3.zero;
        }
    }
}
