using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

public class TowerBuilding : MonoBehaviour
{
    [SerializeField] private List<GameObject> towerPrefabs;

    private GameObject currentTower;

    private int currentTowerCost;

    private Vector3 mousePosition = new Vector3();

    [SerializeField] private SpriteRenderer spriteRenderer, rangeDisplay;
    private TextMeshPro textMeshPro;

    private bool isDisplaying;

    [Header("Placement Rules")]
    [Tooltip("The logic tilemap you paint the level on (Tilemap_Background).")]
    [SerializeField] private Tilemap pathTilemap;
    [Tooltip("The tile used for the path (the dirt tile). Towers can't be placed on it.")]
    [SerializeField] private TileBase pathTile;
    [Tooltip("Width and height (in world units) of the area a tower occupies on the ground.")]
    [SerializeField] private float towerFootprint = 1f;
    [Tooltip("Minimum distance between the centres of two towers.")]
    [SerializeField] private float minTowerDistance = 1.5f;

    private void Start()
    {
        textMeshPro = spriteRenderer.GetComponentInChildren<TextMeshPro>();
        rangeDisplay.gameObject.SetActive(false);
        spriteRenderer.gameObject.SetActive(false);
    }

    /// <summary>
    /// Toggles the display of the tower being placed.
    /// </summary>
    public void ToggleDisplay()
    {
        isDisplaying = !isDisplaying;
        if (isDisplaying)
        {
            spriteRenderer.gameObject.SetActive(true);
            rangeDisplay.gameObject.SetActive(false);
            currentTower = null;
            StartCoroutine(DisplayTower());
        }
        else
        {
            spriteRenderer.gameObject.SetActive(false);
            StopAllCoroutines();
            spriteRenderer.sprite = null;
            currentTower = null;
        }
    }

    /// <summary>
    /// Allows the player to click on a tower button in the UI to select which tower they want to place. The index parameter corresponds to the position of the tower prefab in the towerPrefabs list.
    /// </summary>
    /// <param name="index"> The index of the tower prefab in the towerPrefabs list. </param>
    public void SetCurrentTower(int index)
    {
        if (!isDisplaying) ToggleDisplay();

        if (index - 1 < 0 || index - 1 >= towerPrefabs.Count)
        {
            Debug.LogWarning("Invalid tower index.");
            textMeshPro.text = "";
            currentTower = null;
            spriteRenderer.sprite = null;
            rangeDisplay.gameObject.SetActive(false);
            return;
        }
        currentTower = towerPrefabs[index - 1];

        TowerData data = currentTower.GetComponent<Tower>().MyTowerData;
        currentTowerCost = data.TowerCost;

        float diameter = data.TowerRange * 2f * currentTower.transform.localScale.x;
        float parentScale = spriteRenderer.transform.lossyScale.x;
        rangeDisplay.transform.localScale = Vector3.one * (diameter / parentScale);
        rangeDisplay.gameObject.SetActive(true);
    }

    /// <summary>
    /// A coroutine that continuously updates the position and appearance of the tower being placed, as well as checks if it can be placed at the current mouse position.
    /// </summary>
    /// <returns></returns>
    private IEnumerator DisplayTower()
    {

        while (true)
        {

            if (currentTower == null)
            {
                textMeshPro.text = "";
                rangeDisplay.gameObject.SetActive(false);
            }
            else
            {
                Sprite dataSprite = currentTower.GetComponent<Tower>().MyTowerData.TowerSprite;
                spriteRenderer.sprite = dataSprite != null ? dataSprite : currentTower.GetComponent<SpriteRenderer>().sprite;
            }

            // Update the position of the tower being placed to follow the mouse cursor.
            mousePosition = new Vector3(Camera.main.ScreenToWorldPoint(Input.mousePosition).x, Camera.main.ScreenToWorldPoint(Input.mousePosition).y, 0);
            spriteRenderer.gameObject.transform.position = mousePosition;
            if (currentTower != null) textMeshPro.text = currentTowerCost + "$";

            // Change the color of the tower being placed to indicate whether it can be placed or not.
            if (!CheckPlacementValidity())
            {
                spriteRenderer.color = new Color(1, 0, 0, 0.5f);
            }
            else
            {
                spriteRenderer.color = new Color(0, 1, 0, 0.5f);
            }

            if (Input.GetMouseButtonDown(0) && CheckPlacementValidity() && currentTower != null) PlaceTower();
            else if (Input.GetMouseButtonDown(0)) Debug.Log("Cannot place tower here.");

            yield return null;
        }
    }

    /// <summary>
    /// Places the currently selected tower at the mouse position if the player has enough money and the game is not paused.
    /// </summary>
    private void PlaceTower()
    {
        if (GameManager.Instance.IsGamePaused) return;

        Debug.Log("Placing tower: " + currentTower.name);

        GameManager.Instance.ChangeValue("Money", -currentTowerCost);

        GameObject newTower = Instantiate(currentTower, mousePosition, Quaternion.identity);

        Tower placedTower = newTower.GetComponent<Tower>();
        placedTower.SetTotalSpent(currentTowerCost);
        AudioManager.Instance.PlayEffect(placedTower.MyTowerData.TowerPlaceSFX);

        ToggleDisplay();
    }

    private bool CheckPlacementValidity()
    {
        bool overUI = EventSystem.current.IsPointerOverGameObject();
        bool tooExpensive = currentTowerCost > GameManager.Instance.playerMoney;

        if (tooExpensive) textMeshPro.color = Color.red;
        else textMeshPro.color = Color.greenYellow;

        return !overUI && !tooExpensive && !IsTooCloseToTowers(mousePosition) && !IsOnTopOfPath(mousePosition);
    }

    /// <summary>
    /// Checks if the mouse (where the new tower will spawn) is too close to the dirt tiles or outside the map.
    /// </summary>
    /// <param name="center"> The position to compare to the tower's center. </param>
    /// <returns></returns>
    private bool IsOnTopOfPath(Vector3 center)
    {
        float half = towerFootprint / 2f - 0.01f;
        Vector3Int minCell = pathTilemap.WorldToCell(center - new Vector3(half, half, 0));
        Vector3Int maxCell = pathTilemap.WorldToCell(center + new Vector3(half, half, 0));

        for (int x = minCell.x; x <= maxCell.x; x++)
        {
            for (int y = minCell.y; y <= maxCell.y; y++)
            {
                TileBase tile = pathTilemap.GetTile(new Vector3Int(x, y, 0));
                if ( tile == pathTile) return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Checks if the mouse (where the new tower will spawn) is too close to placed towers.
    /// </summary>
    /// <param name="center"> The position to compare to the tower's center. </param>
    /// <returns></returns>
    private bool IsTooCloseToTowers(Vector3 center)
    {
        foreach(Tower tower in TowerMenu.Instance.Towers)
        {
            if (Vector2.Distance(tower.transform.position, center) < minTowerDistance) return true;
        }
        return false ;
    }
}