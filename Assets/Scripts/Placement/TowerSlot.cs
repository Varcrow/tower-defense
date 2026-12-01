using UnityEngine;

public class TowerSlot : MonoBehaviour
{
    private bool isOccupied = false;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnMouseDown()
    {
        if (!isOccupied)
        {
            PlaceTower();
        }
    }

    private void PlaceTower()
    {
        // Don't place another tower if this slot is occupied
        if (isOccupied)
        {
            return;
        }

        // Get the selected tower
        GameObject towerPrefab =
            TowerSelectionManager.Instance.selectedTowerPrefab;

        int towerCost =
            TowerSelectionManager.Instance.selectedTowerCost;

        // Make sure a tower has been selected
        if (towerPrefab == null)
        {
            Debug.Log("No tower selected!");
            return;
        }

        // Find the GameManager
        GameManager gm = FindFirstObjectByType<GameManager>();

        if (gm == null)
        {
            Debug.LogWarning("GameManager not found!");
            return;
        }

        // Check whether the player can afford the tower
        if (!gm.TrySpend(towerCost))
        {
            Debug.Log("Not enough money to buy this tower!");
            return;
        }

        // Place the tower
        Instantiate(towerPrefab, transform.position, Quaternion.identity);

        // Mark this slot as occupied
        isOccupied = true;

        // Hide the hexagon
        GetComponent<SpriteRenderer>().enabled = false;

        Debug.Log("Tower purchased for $" + towerCost);
    }
}
