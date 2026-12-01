using UnityEngine;
using TMPro;

public class TowerInfoUI : MonoBehaviour
{
    public static TowerInfoUI Instance;

    [Header("UI References")]
    public GameObject infoPanel;
    public TMP_Text towerName;
    public TMP_Text damageText;
    public TMP_Text rangeText;
    public TMP_Text attackSpeedText;

    private void Awake()
    {
        Instance = this;
        infoPanel.SetActive(false);
    }

    public void ShowTowerInfo(TowerAttack tower)
    {
        if (tower == null)
            return;

        towerName.text = tower.gameObject.name.Replace("(Clone)", "");
        damageText.text = "Damage: " + tower.attackDamage;
        rangeText.text = "Range: " + tower.attackRange;
        attackSpeedText.text = "Attack Speed: " + tower.attackSpeed;

        infoPanel.SetActive(true);
    }

    public void HideTowerInfo()
    {
        infoPanel.SetActive(false);
    }
}
