using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Pan2DMovement : MonoBehaviour
{
    public float speed;
    public float defaultSpeed;
    public float maxSpeed;
    public float timeToMaxSpeed;
    public float timeToDefaultSpeed;
    float timeElapsed;
    Rigidbody rb;
    public float jumpForce;
    public bool grounded;
    public float gravityForce;
    public bool enableMovement;
    bool rampSprint;
    



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enableMovement = true;
        rb = GetComponent<Rigidbody>();
        grounded = true;
        rampSprint = false;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (enableMovement)
        {
            //Sprint Code
            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                rampSprint = true;
            }
            if (Input.GetKeyUp(KeyCode.LeftShift))
            {
                rampSprint = false;
            }
            CheckSprint();

            //General Movement Code
            
            //transform.Translate(moveVector * (speed) * Time.deltaTime);

            

            //Jump Code
            if (Input.GetKeyDown(KeyCode.Space) && grounded)
            {
                grounded = false;
                rb.AddForce(new Vector3(0, jumpForce, 0), ForceMode.Impulse);
            }

            
        }
    }

    private void FixedUpdate()
    {
        float xMove = Input.GetAxis("Horizontal");
        Vector3 moveVector = new Vector3(xMove, 0, 0);
        Debug.Log(moveVector);
        rb.AddForce(Physics.gravity * 2f * gravityForce, ForceMode.Force);
        rb.linearVelocity = new Vector3(moveVector.x * speed, rb.linearVelocity.y, moveVector.z * speed);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "Ground")
        {
            grounded = true;
        }
        
    }

    void OnCollisionExit(Collision collision)
    {
        
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.transform.name == "Exit")
        {
            GetComponent<Sequence1>().setExit(true);
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.transform.name == "Exit")
        {
            GetComponent<Sequence1>().setExit(false);
        }
    }

    void CheckSprint()
    {
        if (rampSprint && speed != maxSpeed)
        {
            timeElapsed += Time.deltaTime;
            float completed = timeElapsed / timeToMaxSpeed;
            speed = Mathf.Lerp(speed, maxSpeed, completed);
            if (speed == maxSpeed)
            {
                timeElapsed = 0;
            }
        }
        if (!rampSprint && speed != defaultSpeed)
        {
            timeElapsed += Time.deltaTime;
            float completed = timeElapsed / timeToDefaultSpeed;
            speed = Mathf.Lerp(speed, defaultSpeed, completed);
            if (speed == defaultSpeed)
            {
                timeElapsed = 0;
            }
        }
    }
}
