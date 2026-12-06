using UnityEngine;

// Hinweis: GameObject im Editor mit Tag "Barricade" versehen (siehe Leveldesign-Doc).
public class Barricade : MonoBehaviour
{
    public int maxBoards = 6;
    public float healthPerBoard = 50f;
    public float repairTimePerBoard = 1f;
    public int repairCostPerBoard = 20;
    public GameObject[] boardMeshes;
    public BoxCollider barricadeCollider;

    int currentBoards;
    float currentHealth;

    public bool IsFullyOpen => currentBoards <= 0;
    public event System.Action<int> OnBoardCountChanged;

    void Awake()
    {
        currentBoards = maxBoards;
        currentHealth = maxBoards * healthPerBoard;
        for (int i = 0; i < boardMeshes.Length; i++)
            if (boardMeshes[i]) boardMeshes[i].SetActive(true);
        if (barricadeCollider) barricadeCollider.enabled = true;
    }

    public void TakeDamage(float dmg)
    {
        currentHealth -= dmg;
        while (currentBoards > 0 && currentHealth <= (currentBoards - 1) * healthPerBoard)
        {
            currentBoards--;
            if (currentBoards < boardMeshes.Length && boardMeshes[currentBoards])
                boardMeshes[currentBoards].SetActive(false);
            OnBoardCountChanged?.Invoke(currentBoards);
        }
        if (currentBoards <= 0 && barricadeCollider)
            barricadeCollider.enabled = false;
    }

    public bool TryRepair(GoldManager gold)
    {
        if (currentBoards >= maxBoards) return false;
        if (!gold.TrySpend(repairCostPerBoard)) return false;

        if (currentBoards < boardMeshes.Length && boardMeshes[currentBoards])
            boardMeshes[currentBoards].SetActive(true);

        currentBoards++;
        currentHealth = currentBoards * healthPerBoard;

        if (barricadeCollider) barricadeCollider.enabled = true;
        OnBoardCountChanged?.Invoke(currentBoards);
        return true;
    }
}
