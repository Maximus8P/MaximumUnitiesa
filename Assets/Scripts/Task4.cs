using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class Task4 : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float force;
    void Start()
    {
        rb.AddForce(Vector3.up * force, ForceMode.Impulse);
    }
}