using UnityEngine;

public class DropImage : MonoBehaviour
{
    public enum DropType { Type1, Type2, Type3, Type4, Type5 } // Five types
    public DropType dropType;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Hand-playable"))
        {
            switch (dropType)
            {
                case DropType.Type1:
                    Debug.Log("Triggered script for Type1");
                    // Add behavior for Type1
                    break;
                case DropType.Type2:
                    Debug.Log("Triggered script for Type2");
                    // Add behavior for Type2
                    break;
                case DropType.Type3:
                    Debug.Log("Triggered script for Type3");
                    // Add behavior for Type3
                    break;
                case DropType.Type4:
                    Debug.Log("Triggered script for Type4");
                    // Add behavior for Type4
                    break;
                case DropType.Type5:
                    Debug.Log("Triggered script for Type5");
                    // Add behavior for Type5
                    break;
            }
            Destroy(gameObject); // Remove the caught image
        }
    }
}
