using UnityEngine;
using Mirror;
using System;

public class Health : NetworkBehaviour
{
    public Action OnDeath;

    [SyncVar(hook = ("OnHealthChanged"))]
    public float current = 100f;
    public float maxHealth = 100f;

    public override void OnStartServer()
    {
        base.OnStartServer();

        current = maxHealth;
    }

    [Server]
    public void TakeDamage(float _dmg)
    { 
        current = Mathf.Clamp(current - _dmg, 0f, maxHealth);

        if (current <= 0f)
        {
            OnDeath.Invoke();
        }
    }

    private void OnHealthChanged(float _oldValue, float _newValue)
    {
        Debug.Log($"Client_{netId}: Health changed from {_oldValue} to {_newValue}.");
    }
}