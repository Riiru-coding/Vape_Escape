using UnityEngine;

public class DropSpawner : MonoBehaviour
{
    public GameObject[] dropPrefabs; // Assign the 5 different images
    public RectTransform canvasRect; // Assign the Canvas here

    public float minX;
    public float maxX;
    public float spawnY;
    public float spawnInterval = 1.5f; // Time between drops

    private void Start()
    {
        InvokeRepeating("SpawnDropImage", 1f, spawnInterval);
    }

    void SpawnDropImage()
    {
        if (dropPrefabs.Length > 0)
        {
            int index = Random.Range(0, dropPrefabs.Length);

            // Calculate spawn position relative to the Canvas UI
            Vector3 spawnPosition = new Vector3(Random.Range(minX, maxX), spawnY, 0);

            GameObject newDrop = Instantiate(dropPrefabs[index], spawnPosition, Quaternion.identity, canvasRect);
        }
    }
}
