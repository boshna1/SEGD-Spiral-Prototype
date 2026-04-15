using Mono.Cecil.Cil;
using UnityEngine;
using UnityEngine.Networking.PlayerConnection;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FP3DMovement : MonoBehaviour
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
    public float mouseSensitivity;
    public Transform playerBody;
    float xRotation;
    float yRotation;
    public bool enableJump;
    public Text text;
    bool nearBed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nearBed = false;
        enableJump = true;
        enableMovement = true;
        rb = GetComponent<Rigidbody>();
        grounded = true;
        rampSprint = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (nearBed && Input.GetKeyDown(KeyCode.E))
        {
            SceneManager.LoadScene("Sequence3");
        }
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
            
            if (Input.GetKeyDown(KeyCode.Space) && grounded && enableJump)
            {
                grounded = false;
                rb.AddForce(new Vector3(0, jumpForce, 0), ForceMode.Impulse);
            }
            

            float xMouse = Input.GetAxis("Mouse X") * mouseSensitivity;
            float yMouse = Input.GetAxis("Mouse Y") * mouseSensitivity;

            xRotation -= yMouse;
            xRotation = Mathf.Clamp(xRotation, -90f,90f);
            yRotation += xMouse;

            transform.GetChild(0).localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            transform.rotation = Quaternion.Euler(0, yRotation, 0f);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "Ground")
        {
            grounded = true;
        }
        if (collision.transform.name == "Bed")
        {
            text.color = new Color(255, 255, 255, 1);
        }
        nearBed = true;
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.transform.name == "Bed")
        {
            text.color = new Color(255, 255, 255, 0);
        }
        nearBed = false;
    }

    private void FixedUpdate()
    {
        rb.AddForce(Physics.gravity * 2f * gravityForce, ForceMode.Acceleration);
        float xMove = Input.GetAxis("Horizontal");
        float yMove = Input.GetAxis("Vertical");
        Vector3 forward = Vector3.Normalize(transform.GetChild(0).forward);
        Vector3 right = Vector3.Normalize(transform.GetChild(0).right);
        forward.y = 0;
        right.y = 0;
        Vector3 moveVector = xMove * right + yMove * forward;
        Debug.Log(moveVector);
        rb.linearVelocity = moveVector * speed + new Vector3(0, rb.linearVelocity.y, 0);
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
