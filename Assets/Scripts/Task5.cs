using UnityEngine;

public class Lever : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Animator animator2;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            animator.SetBool("IsOn", true);
            animator2.SetBool("IsOpen", true);
        }
    }
}

