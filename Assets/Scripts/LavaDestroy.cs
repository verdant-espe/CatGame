using Unity.VisualScripting;
using UnityEngine;

public class LavaDestroy : MonoBehaviour
{

    void OnTriggerEnter(Collider other)
    {
        // If lava touches interactable, destroy interactable
        if (other.gameObject.tag == "Interactable")
        {
            Destroy(other.gameObject);
        }
    }
}
