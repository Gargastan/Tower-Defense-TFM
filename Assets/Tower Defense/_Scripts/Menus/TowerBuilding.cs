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

    [SerializeField] private SpriteRenderer spriteRenderer, rangeDisplay;
    private TextMeshPro textMeshPro;

    private bool isDisplaying;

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
        BoxCollider2D buildSize = spriteRenderer.gameObject.GetComponentInChildren<BoxCollider2D>();

        bool overUI = EventSystem.current.IsPointerOverGameObject();
        bool tooExpensive = currentTowerCost > GameManager.Instance.playerMoney;

        if (tooExpensive) textMeshPro.color = Color.red;
        else textMeshPro.color = Color.yellow;
        return !overUI && !tooExpensive;
    }
}