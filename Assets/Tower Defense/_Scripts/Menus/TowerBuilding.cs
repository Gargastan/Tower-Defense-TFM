using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class TowerBuilding : MonoBehaviour
{
    [SerializeField] private List<GameObject> towerPrefabs;

    private GameObject currentTower;

    private int currentTowerCost;

    private Vector3 mousePosition = new Vector3();

    [SerializeField] private SpriteRenderer spriteRenderer;
    private TextMeshPro textMeshPro;

    private bool canPlaceHere = true, isDisplaying;

    private void Start()
    {
        textMeshPro = spriteRenderer.GetComponentInChildren<TextMeshPro>();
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
        if(!isDisplaying)
        {
            currentTowerCost = currentTower.GetComponent<Tower>().MyTowerData[(int)TowerRank.Base].TowerCost;
            ToggleDisplay();
            spriteRenderer.gameObject.SetActive(true);
            StartCoroutine(DisplayTower());

        }
        if (index - 1 < 0 || index - 1 >= towerPrefabs.Count)
        {
            Debug.LogWarning("Invalid tower index.");
            textMeshPro.text = "";
            currentTower = null;
            spriteRenderer.sprite = null;
            return;
        }
        currentTower = towerPrefabs[index - 1];
    }

    /// <summary>
    /// A coroutine that continuously updates the position and appearance of the tower being placed, as well as checks if it can be placed at the current mouse position.
    /// </summary>
    /// <returns></returns>
    private IEnumerator DisplayTower()
    {
        while (true)
        {
            // No tower selected: nothing to show or place.
            if (currentTower==null) textMeshPro.text = "";
            else
            {
                // Always show the selected tower, even if it can't be placed.
                spriteRenderer.sprite = currentTower.GetComponent<SpriteRenderer>().sprite;
                
            }


            // Update the position of the tower being placed to follow the mouse cursor.
            mousePosition = new Vector3(Camera.main.ScreenToWorldPoint(Input.mousePosition).x, Camera.main.ScreenToWorldPoint(Input.mousePosition).y, 0);
            spriteRenderer.gameObject.transform.position = mousePosition;
            if(currentTower!=null) textMeshPro.text = currentTowerCost + "$";

            // Change the color of the tower being placed to indicate whether it can be placed or not.
            if (!CheckPlacementValidity())
            {
                spriteRenderer.color = new Color(1, 0, 0, 0.5f);
            }
            else
            {
                spriteRenderer.color = new Color(0, 1, 0, 0.5f);
            }

            // Prevents placing a tower when clicking on UI elements, when you are not allowed to place a tower, or when no tower is selected.
            if (Input.GetMouseButtonDown(0) && CheckPlacementValidity() && currentTower!=null) PlaceTower();
            else if (Input.GetMouseButtonDown(0))Debug.Log("Cannot place tower here.");

            // Wait for the next frame before continuing the loop.
            yield return null;
        }
    }

    /// <summary>
    /// Places the currently selected tower at the mouse position if the player has enough money and the game is not paused.
    /// </summary>
    private void PlaceTower()
    {
        if(GameManager.Instance.IsGamePaused) return;

        Debug.Log("Placing tower: " + currentTower.name);

        GameManager.Instance.ChangeValue("Money", -currentTower.GetComponent<Tower>().MyTowerData[(int)TowerRank.Base].TowerCost);

        GameObject newTower = Instantiate(currentTower, mousePosition, Quaternion.identity);

        ToggleDisplay();

    }

    private bool CheckPlacementValidity()
    {
        BoxCollider2D buildSize = spriteRenderer.gameObject.GetComponentInChildren<BoxCollider2D>();

        bool overUI = EventSystem.current.IsPointerOverGameObject();
        bool tooExpensive = currentTowerCost > GameManager.Instance.playerMoney;

        if (tooExpensive) textMeshPro.color = Color.red;
        else textMeshPro.color = Color.yellow;
        return !overUI && !tooExpensive;
    }
}
