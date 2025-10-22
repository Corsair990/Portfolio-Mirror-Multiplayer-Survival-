using UnityEngine;
using Mirror;
using System.Collections.Generic;

public class WeaponManager : NetworkBehaviour
{
    [Header("Component & Asset References")]
    [SerializeField] private Transform weaponHolder;
    [SerializeField] private WeaponDatabase weaponDatabase;
    [SerializeField] private LagCompensator lagCompensator;

    private Camera cam;
    private GameObject currentWeaponInstance;

    [Header("Setup")]
    [SerializeField] private List<WeaponData> startingWeapons;

    // SyncList for owned weapon IDs
    private readonly SyncList<string> ownedWeaponIds = new SyncList<string>();

    // SyncVar for current weapon ID
    [SyncVar(hook = nameof(OnWeaponChanged))]
    private string currentWeaponId;

    public void Start()
    {
        if (weaponDatabase == null)
        {
            weaponDatabase = Resources.Load<WeaponDatabase>("Weapons");
        }
    }

    public override void OnStartServer()
    {
        foreach (var weapon in startingWeapons)
        {
            if (!string.IsNullOrEmpty(weapon.weaponId))
            {
                ownedWeaponIds.Add(weapon.weaponId);
            }
        }

        if (ownedWeaponIds.Count > 0)
        {
            currentWeaponId = ownedWeaponIds[0];
        }
    }

    public override void OnStartAuthority()
    {
        base.OnStartAuthority();
        cam = Camera.main;
        if (cam == null) Debug.LogError("WeaponManager could not find the Main Camera!");
        if (ownedWeaponIds.Count > 0) CmdSwitchWeapon(ownedWeaponIds[0]);
    }

    void OnWeaponChanged(string _oldId, string _newId)
    {
        if (currentWeaponInstance != null)
            Destroy(currentWeaponInstance);

        if (string.IsNullOrEmpty(_newId)) return;

        WeaponData newWeaponData = weaponDatabase.GetWeaponById(_newId);
        if (newWeaponData != null && newWeaponData.weaponPrefab != null)
        {
            currentWeaponInstance = Instantiate(newWeaponData.weaponPrefab, weaponHolder);
        }
        else
        {
            Debug.LogError($"Weapon prefab is null or weapon not found for ID: {_newId}");
        }
    }

    void Update()
    {
        if (!isOwned) return;

        if (Input.GetKeyDown(KeyCode.Alpha1)) { if (ownedWeaponIds.Count > 0) CmdSwitchWeapon(ownedWeaponIds[0]); }
        if (Input.GetKeyDown(KeyCode.Alpha2)) { if (ownedWeaponIds.Count > 1) CmdSwitchWeapon(ownedWeaponIds[1]); }

        if (Input.GetMouseButtonDown(0) && cam != null)
        {
            if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, 100f))
            {
                Debug.DrawRay(cam.transform.position, cam.transform.forward, Color.red, 10f);

                if (hit.collider.TryGetComponent<LagCompensator>(out var targetComp) && targetComp.netIdentity != netIdentity)
                {
                    CmdFireShot(targetComp.netIdentity, cam.transform.position, hit.point);
                }
            }
        }
    }

    [Command]
    void CmdSwitchWeapon(string _weaponId)
    {
        if (ownedWeaponIds.Contains(_weaponId))
        {
            currentWeaponId = _weaponId;
            Debug.Log($"Server: Swapped weapon to {_weaponId}.");
        }
    }

    [Command]
    private void CmdFireShot(NetworkIdentity _target, Vector3 _origin, Vector3 _hitPoint)
    {
        Debug.DrawRay(_origin, _hitPoint, Color.red, 10f);

        if (!_target.TryGetComponent(out LagCompensator compensator)) return;

        if (compensator.RaycastCheck(connectionToClient, _origin, _hitPoint, 0.05f, LayerMask.NameToLayer("Hitbox"), out RaycastHit hit))
        {
            Debug.Log($"Server confirmed lag-compensated hit on: {_target.name}");

            if (_target.TryGetComponent(out Health health))
            {
                WeaponData weaponData = weaponDatabase.GetWeaponById(currentWeaponId);
                
                if (weaponData != null)
                {
                    health.TakeDamage(weaponData.damage);
                }
            }
        }
        else
        {
            Debug.Log($"Server rejected hit on {_target.name}");
        }
    }

    [Server]
    public void GiveWeapon(string _weaponId)
    {
        if (!ownedWeaponIds.Contains(_weaponId))
            ownedWeaponIds.Add(_weaponId);

        if (string.IsNullOrEmpty(currentWeaponId))
            currentWeaponId = _weaponId;
    }
}
