using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] itemsToSpawn; // Array of UI prefabs (Formaldehyde, Acrolein, etc.)
    public RectTransform canvasTransform; // Reference to the Canvas
    public float spawnInterval = 2f;
    public float minX = 100f; // Minimum X (Canvas space)
    public float maxX = 500f; // Maximum X (Canvas space)
    public float spawnY = 600f; // Fixed Y (Canvas space)

    private HashSet<string> caughtItems = new HashSet<string>(); // Track caught items

    private void Start()
    {
        InvokeRepeating("SpawnItem", 0f, spawnInterval);
    }

    public void MarkItemAsCaught(string itemName)
    {
        if (!caughtItems.Contains(itemName))
        {
            caughtItems.Add(itemName);
            Debug.Log(itemName + " caught! It will no longer spawn.");
        }
    }

    private void SpawnItem()
    {
        List<GameObject> availableItems = new List<GameObject>();

        // Only add items that have NOT been caught
        foreach (GameObject item in itemsToSpawn)
        {
            if (!caughtItems.Contains(item.name)) // Exact match to prefab name
            {
                availableItems.Add(item);
            }
        }

        if (availableItems.Count > 0)
        {
            GameObject selectedItem = availableItems[Random.Range(0, availableItems.Count)];
            float randomX = Random.Range(minX, maxX); // Random X within Canvas space
            Vector3 spawnPosition = new Vector3(randomX, spawnY, 0f); // Set spawn position

            GameObject newItem = Instantiate(selectedItem, canvasTransform);
            newItem.name = selectedItem.name; // Ensure the name is set correctly (removes "(Clone)")
            newItem.GetComponent<RectTransform>().anchoredPosition = spawnPosition; // Set position within Canvas
        }
        else
        {
            Debug.Log("All items caught! Stopping spawn.");
            CancelInvoke("SpawnItem"); // Stop spawning when all items are caught
        }
    }
}
