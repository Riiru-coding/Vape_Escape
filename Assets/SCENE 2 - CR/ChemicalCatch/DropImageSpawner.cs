using UnityEngine;

public class DropImageSpawner : MonoBehaviour
{
    public GameObject[] dropPrefabs; // Assign 5 different images in the Inspector
    public Transform spawnPoint;
    public float spawnInterval = 2f;
    public float fallSpeed = 300f;
    public float minX, maxX;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnDropImage), 1f, spawnInterval);
    }

    void SpawnDropImage()
{
    if (dropPrefabs.Length > 0)
    {
        int index = Random.Range(0, dropPrefabs.Length); // Pick a random image
        Vector3 spawnPosition = new Vector3(Random.Range(minX, maxX), spawnPoint.position.y, 0);
        GameObject newDrop = Instantiate(dropPrefabs[index], spawnPosition, Quaternion.identity, spawnPoint.parent);

        Rigidbody2D rb = newDrop.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = new Vector2(0, -fallSpeed);
    }
}

}
