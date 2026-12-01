using UnityEngine;

public class TowerButton : MonoBehaviour
{
    [Header("Tower Settings")]
    public GameObject towerPrefab;
    public int towerCost = 20;

    public void SelectTower()
    {
        TowerSelectionManager.Instance.selectedTowerPrefab = towerPrefab;
        TowerSelectionManager.Instance.selectedTowerCost = towerCost;
    }
}
