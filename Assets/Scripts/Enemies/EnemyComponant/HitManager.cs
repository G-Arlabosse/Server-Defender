using UnityEngine;

public class HitManager : MonoBehaviour
{
    [SerializeField] private Rigidbody rigidBody;
    [SerializeField] private EnemyCore enemyCorp;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
    }

    public void Push(Vector3 direction, float force)
    {
        rigidBody.AddForce(direction * force, ForceMode.Impulse);
    }


}
