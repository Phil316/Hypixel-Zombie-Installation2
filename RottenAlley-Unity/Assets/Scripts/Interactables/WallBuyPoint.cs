using UnityEngine;

public class WallBuyPoint : MonoBehaviour
{
    public GameObject weaponPrefab;
    public string weaponName;
    public int cost = 1500;
    public Transform weaponHolder;

    public bool Interact(GameObject player, GoldManager gold)
    {
        if (!gold.TrySpend(cost)) return false;

        Transform slot = player.transform.Find("WeaponSlot");
        if (!slot) slot = weaponHolder;
        if (!slot) return false;

        if (slot.childCount > 0) Destroy(slot.GetChild(0).gameObject);
        Instantiate(weaponPrefab, slot);
        return true;
    }
}
