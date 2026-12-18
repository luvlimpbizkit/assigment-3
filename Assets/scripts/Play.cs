using UnityEngine;

public class Play : MonoBehaviour
{
    [SerializeField] private GameObject canvas;
    [SerializeField] private GameObject inventoryCanvas;

    private bool isInventoryOpen = false;

    void Awake()
    {
        canvas.SetActive(true);
        inventoryCanvas.SetActive(false);
    }

    public void CloseCanvas()
    {
        canvas.SetActive(false);
    }

    public void CloseInventoryCanvas()
    {
        isInventoryOpen = false;
        inventoryCanvas.SetActive(false);
    }

    public void OpenInventoryCanvas()
    {
        isInventoryOpen = true;
        inventoryCanvas.SetActive(true);
    }

    public void ToggleInventoryCanvas()
    {
        isInventoryOpen = !isInventoryOpen;
        inventoryCanvas.SetActive(isInventoryOpen);
    }

    private void Update()
    {
        // Trigger once when E is pressed down
        if (Input.GetKeyDown(KeyCode.E))
        {
            ToggleInventoryCanvas();
        }
    }
}