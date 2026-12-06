using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    public Text healthText;
    public Text ammoText;
    public Text goldText;
    public Text waveText;
    public PlayerController playerController;
    public WeaponController weaponController;
    public GoldManager goldManager;
    public WaveManager waveManager;

    void Start()
    {
        goldManager.OnGoldChanged += OnGoldChanged;
        waveManager.OnWaveStarted += OnWaveStarted;
        weaponController.OnAmmoChanged += OnAmmoChanged;

        OnGoldChanged(goldManager.currentGold);
        OnWaveStarted(waveManager.currentWave);
        OnAmmoChanged(weaponController.CurrentAmmo, weaponController.MaxAmmo);
    }

    void Update()
    {
        healthText.text = string.Format("HP: {0:0}", playerController.CurrentHealth);
    }

    void OnGoldChanged(int gold)
    {
        goldText.text = string.Format("Gold: {0}", gold);
    }

    void OnWaveStarted(int wave)
    {
        waveText.text = string.Format("Welle {0}", wave);
    }

    void OnAmmoChanged(int current, int max)
    {
        ammoText.text = string.Format("{0} / {1}", current, max);
    }

    void OnDestroy()
    {
        if (goldManager != null) goldManager.OnGoldChanged -= OnGoldChanged;
        if (waveManager != null) waveManager.OnWaveStarted -= OnWaveStarted;
        if (weaponController != null) weaponController.OnAmmoChanged -= OnAmmoChanged;
    }
}
