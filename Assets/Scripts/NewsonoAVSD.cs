using UnityEngine;

public class AWSD : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    private Vector3 moveInput;
    private bool activeMove;
    private bool activeCode;
    private bool activeJump;
    private void FixedUpdate()
    {
        if (activeMove == true && activeCode == true)
        {
            rb.AddForce(moveInput * 50, ForceMode.Force);  
        }
        if (activeMove == true && activeJump == true)
        {
            //rb.AddForce(Vector3.up * 5, ForceMode.Impulse);
        }
    }
    private void Update()
    {
        if (activeMove == true)
        {
            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");
            moveInput = new Vector3(x, 0f, z).normalized;
            if (moveInput.magnitude != 0)
            {
                activeCode = true;
            }
            else
            {
                activeCode = false;
            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                activeJump = true;
            }
            if (Input.GetKeyUp(KeyCode.Space))
            {
                activeJump = false;
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            activeMove = true;
            
        }
        else if (other.CompareTag("Finish"))
        {
            print("Good");
        }
    }
    //private void OnTriggerExit(Collider other)
    //{
    //    if (other.CompareTag("Ground"))
    //    {
    //        activeMove = false;
    //    }
    //}

}

