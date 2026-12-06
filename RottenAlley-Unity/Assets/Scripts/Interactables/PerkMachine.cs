using UnityEngine;
using System;

public class PerkMachine : MonoBehaviour
{
    public string perkName;
    public int cost = 2000;
    public bool requiresPower = true;
    public Action<GameObject> OnPerkApplied;

    public void TryPurchase(GameObject player, GoldManager gold, PowerSystem power)
    {
        if (requiresPower && !power.IsPowerOn) return;
        if (gold.TrySpend(cost))
        {
            OnPerkApplied?.Invoke(player);
        }
    }
}
