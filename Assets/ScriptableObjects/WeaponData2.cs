using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Weapon")]
public class WeaponData2 : ScriptableObject
{
    public string weaponName;
    public int damage;
    public float range;
}
