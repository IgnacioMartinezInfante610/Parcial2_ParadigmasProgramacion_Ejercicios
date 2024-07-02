using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponController2 : MonoBehaviour
{
    public WeaponData2 weaponData; 

    void Start()
    {
        Debug.Log("Weapon Name: " + weaponData.weaponName);
        Debug.Log("Damage: " + weaponData.damage);
        Debug.Log("Range: " + weaponData.range);
    }
}
