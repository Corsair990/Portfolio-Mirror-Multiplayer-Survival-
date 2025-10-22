using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Weapon Database", menuName = "Weapons/Database")]
public class WeaponDatabase : ScriptableObject
{
    public List<WeaponData> weapons = new List<WeaponData>();

    public WeaponData GetWeaponById(string id)
    {
        return weapons.Find(w => w.weaponId == id);
    }
}