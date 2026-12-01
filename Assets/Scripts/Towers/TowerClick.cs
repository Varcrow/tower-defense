using UnityEngine;

public class TowerClick : MonoBehaviour
{
    private TowerRange towerRange;
    private TowerAttack towerAttack;

    private void Awake()
    {
        towerRange = GetComponentInChildren<TowerRange>();
        towerAttack = GetComponent<TowerAttack>();
    }

    private void OnMouseDown()
    {
        // Show range circle
        TowerSelection.Instance.SelectTower(towerRange);

        // Show tower information
        TowerInfoUI.Instance.ShowTowerInfo(towerAttack);
    }
}
