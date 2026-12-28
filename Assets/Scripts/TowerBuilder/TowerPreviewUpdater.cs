using UnityEngine;
using TMPro;

public class TowerPreviewUpdater : MonoBehaviour
{
    [SerializeField] private ChangeLocalizedString towerNameText;
    [SerializeField] private ChangeLocalizedString damageText;
    [SerializeField] private ChangeLocalizedString reloadTimeText;
    [SerializeField] private ChangeLocalizedString attackSpeedText;
    [SerializeField] private ChangeLocalizedString maxAmmoText;

    private void OnEnable()
    {
        TowerBuilder.OnTowerSelected += UpdateDisplay;
    }

    private void OnDisable()
    {
        TowerBuilder.OnTowerSelected -= UpdateDisplay;
    }

    /// <summary>
    /// Updates the stats of a module for display in the tower preview.
    /// </summary>
    /// <param name="stats">The stats of the module to display.</param>
    private void UpdateDisplay(ModuleStats stats)
    {
        towerNameText?.ChangeString("Workshop", stats.towerName);
        damageText?.ChangeString("Workshop", "Damage", stats.damage);
        reloadTimeText?.ChangeString("Workshop", "ReloadTime", stats.reloadTime);
        attackSpeedText?.ChangeString("Workshop", "FireRate", stats.attackSpeed);
        maxAmmoText?.ChangeString("Workshop", "Magazine", stats.maxAmmo);
    }
}
