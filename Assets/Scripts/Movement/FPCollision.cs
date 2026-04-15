using UnityEngine;

public class FPCollision : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "Ground")
        {
            transform.GetChild(0).GetComponent<FP3DMovement>().grounded = true;
        }
    }
}
