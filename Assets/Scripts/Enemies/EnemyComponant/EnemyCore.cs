using UnityEngine;


public delegate void EventHandle(int data);
public enum EnemyType { Melee, Flying, Ranged }
public class EnemyCore : MonoBehaviour, IFactoryObject<EnemyType>
{
    

    [SerializeField] 
    private float hpMax = 5;
    public float hp = 5;
    private int money = 1;
    private float speed;

    public EnemyType type = EnemyType.Melee;

    private Vector3 velocity;


    //[SerializeField] private MovementManager movementManager;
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
        /*
        if (movementManager == null)
        {
            movementManager = GetComponent<MovementManager>();

            Assert.IsNotNull(movementManager);
        }
        */

        if (attackManager == null)
        {
            attackManager = GetComponent<AttackManager>();

            //Assert.IsNotNull(attackManager);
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
        Debug.Log("Get Deactivated BOZO !");
        OnDeath = null;
        alive = false;
        transform.position = new Vector3(-100,-100,-100);
        //movementManager.Clear();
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

    //public void GoTo(Vector3 destination) {movementManager.GoTo(destination); }


    private void FixedUpdate()
    {
        /*
        if (TilesManager.distanceInInt(transform.position, baseLocation) > 1)
            movementManager.FixedMovement();
        else
            attackManager.FixedAttack();
        */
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
            Debug.Log("Desired Velocity: " + desiredVelocity);
        }
        else
        {
            velocity = Vector3.zero;
        }
    }
}
