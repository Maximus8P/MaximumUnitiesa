using UnityEngine;

public class Death : MonoBehaviour
{
    [SerializeField] private GameObject spawn;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.position = spawn.transform.position;
        }
    }
}

