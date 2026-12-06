using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private LayerMask interactMask;
    [SerializeField] private GoldManager goldManager;
    [SerializeField] private PowerSystem powerSystem;

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.E)) return;
        if (playerCamera == null) return;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, interactRange, interactMask)) return;

        GameObject playerRoot = playerCamera.transform.root.gameObject;

        Barricade barricade = hit.collider.GetComponent<Barricade>();
        if (barricade != null)
        {
            barricade.TryRepair(goldManager);
            return;
        }

        PerkMachine perkMachine = hit.collider.GetComponent<PerkMachine>();
        if (perkMachine != null)
        {
            perkMachine.TryPurchase(playerRoot, goldManager, powerSystem);
            return;
        }

        WallBuyPoint wallBuyPoint = hit.collider.GetComponent<WallBuyPoint>();
        if (wallBuyPoint != null)
        {
            wallBuyPoint.Interact(playerRoot, goldManager);
            return;
        }

        if (hit.collider.CompareTag("PowerSwitch"))
        {
            powerSystem.ActivatePower();
        }
    }
}
