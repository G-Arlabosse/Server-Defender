using System.Collections.Generic;
using UnityEngine;
using Unity.Collections;

public class HeadRotation : MonoBehaviour
{
    [SerializeField] private GameObject headPivot;
    private EnemyCore lookAt;

    void Update()
    {
        if (lookAt != null && lookAt.alive)
        {
            Vector3 direction = lookAt.transform.position - headPivot.transform.position;
            Quaternion rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(-90, 90, 0); // Adjust the rotation to face the target
            headPivot.transform.rotation = Quaternion.Lerp(headPivot.transform.rotation, rotation, Time.deltaTime * 5f);
        }
    }

    public void SetLookAt(EnemyCore target)
    {
        lookAt = target;
    }
}