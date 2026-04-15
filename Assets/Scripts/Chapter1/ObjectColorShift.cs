using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines.Interpolators;

public class ObjectColorShift : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Color newColor;
    bool enableLerp;
    public float timeToShift;
    float timeElapsed;
    public Color defaultColor;
    Color currentColor;

    void Start()
    {
        currentColor = Color.white;
    }

    // Update is called once per frame
    void Update()
    {
        if (enableLerp)
        {
            timeElapsed += Time.deltaTime;
            float left = timeElapsed / timeToShift;
             currentColor = Color.Lerp(defaultColor, newColor, left);
            if (currentColor == newColor)
            {
                enableLerp = false;
            }
            GetComponent<MeshRenderer>().material.color = currentColor;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.name == "Player3D")
        {
            enableLerp = true;
        }
    }
}
