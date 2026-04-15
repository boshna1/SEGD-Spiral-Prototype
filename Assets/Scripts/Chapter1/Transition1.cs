using UnityEngine;
using UnityEngine.SceneManagement;

public class Transition1 : MonoBehaviour
{
    float timeElalpsed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timeElalpsed += Time.deltaTime;
        if (timeElalpsed >= 21)
        {
            SceneManager.LoadScene("Sequence2");
        }
    }
}
