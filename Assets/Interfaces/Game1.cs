using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Game1 : MonoBehaviour
{
    public GameObject targetObject; 

    void Start()
    {
        IDamageable damageableTarget = targetObject.GetComponent<IDamageable>();

        if (damageableTarget != null)
        {
            damageableTarget.TakeDamage(20);
        }
        else
        {
            Debug.LogError("El objeto objetivo no tiene un componente IDamageable.");
        }
    }
}
