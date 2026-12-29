using UnityEngine;

public class SelfDestruct : MonoBehaviour
{
    [SerializeField] private float timeBeforeSelfDestruct;

    enum SelfDestructType { DELETE, SHRINK };

    [SerializeField] private SelfDestructType type;

    private float timeSpent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeSpent = 0f;
        if (type == SelfDestructType.DELETE)
            Destroy(gameObject, timeBeforeSelfDestruct);
    }

    private void Update()
    {
        timeSpent += Time.deltaTime;
        if (type == SelfDestructType.SHRINK)
        {
            transform.localScale = Mathf.Lerp(1, 0, timeSpent) * Vector3.one;
            if (transform.localScale == Vector3.zero)
            {
                Debug.Log("Destroy Visual");
                Destroy(gameObject);
            }
        }
    }
}
