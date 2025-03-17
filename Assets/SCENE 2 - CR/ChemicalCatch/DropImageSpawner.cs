using System.Collections.Generic;
using UnityEngine;
using Unity.VisualScripting; // Required for Visual Scripting

public class Spawner : MonoBehaviour
{
    public GameObject[] itemsToSpawn;
    public RectTransform canvasTransform;
    public float spawnInterval = 2f;
    public float minX = 100f;
    public float maxX = 500f;
    public float spawnY = 600f;

    private HashSet<string> caughtItems = new HashSet<string>();
    private bool isSpawning = false; // Controls spawning
    public GameObject eventReceiver; // Object with Visual Scripting

    private void Start()
    {
        // Don't start spawning automatically
    }

    public void StartSpawning()
    {
        if (!isSpawning)
        {
            isSpawning = true;
            InvokeRepeating("SpawnItem", 0f, spawnInterval);
        }
    }

    public void StopSpawning()
    {
        isSpawning = false;
        CancelInvoke("SpawnItem");
    }

    public void MarkItemAsCaught(string itemName)
    {
        if (!caughtItems.Contains(itemName))
        {
            caughtItems.Add(itemName);
            Debug.Log(itemName + " caught! It will no longer spawn.");

            // Check if all items are caught
            if (caughtItems.Count == itemsToSpawn.Length)
            {
                Debug.Log("All chemicals caught! Triggering event.");

                // **Trigger the custom event**
                if (eventReceiver != null)
                {
                    CustomEvent.Trigger(eventReceiver, "allchemicalscaught");
                }

                StopSpawning();
            }
        }
    }

    private void SpawnItem()
    {
        if (!isSpawning) return;

        List<GameObject> availableItems = new List<GameObject>();

        foreach (GameObject item in itemsToSpawn)
        {
            if (!caughtItems.Contains(item.name))
            {
                availableItems.Add(item);
            }
        }

        if (availableItems.Count > 0)
        {
            GameObject selectedItem = availableItems[Random.Range(0, availableItems.Count)];
            float randomX = Random.Range(minX, maxX);
            Vector3 spawnPosition = new Vector3(randomX, spawnY, 0f);

            GameObject newItem = Instantiate(selectedItem, canvasTransform);
            newItem.transform.SetAsLastSibling();
            newItem.name = selectedItem.name;
            newItem.GetComponent<RectTransform>().anchoredPosition = spawnPosition;
        }
        else
        {
            Debug.Log("All items caught! Stopping spawn.");
            StopSpawning();
        }
    }
}
