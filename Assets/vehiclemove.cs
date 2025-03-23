using System.Collections;
using UnityEngine;

public class VehicleMover : MonoBehaviour
{
    public Transform vehicle;
    public float speed = 5f;
    public float minDelay = 1f;
    public float maxDelay = 3f;
    public float startX = -10f;
    public float endX = 10f;
    public bool moveRight = true;

    void Start()
    {
        StartCoroutine(MoveVehicle());
    }

    IEnumerator MoveVehicle()
    {
        while (true)
        {
            vehicle.position = new Vector3(moveRight ? startX : endX, vehicle.position.y, vehicle.position.z);
            
            while ((moveRight && vehicle.position.x < endX) || (!moveRight && vehicle.position.x > startX))
            {
                vehicle.position += (moveRight ? Vector3.right : Vector3.left) * speed * Time.deltaTime;
                yield return null;
            }
            
            float delay = Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(delay);
        }
    }
}
