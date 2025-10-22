using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon Data", menuName = "Weapons/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Info")]
    public string weaponId;

    [Header("Stats")]
    public float damage;
    public float fireRate;
    public int magazineSize;
    public float reloadTime;

    [Header("Prefabs & FX")]
    public GameObject weaponPrefab;
    public GameObject muzzleFlashPrefab;

    public AudioClip fireSound;
    public AudioClip reloadSound;
}