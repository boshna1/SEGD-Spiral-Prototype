using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEditorInternal.ReorderableList;
using UnityEngine.UI;

public class Sequence1 : MonoBehaviour
{
    bool nearExit;
    public Text textExit;
    public float defaultA;
    public float toA;
    public float timeToA;
    public float timeToDefA;
    public float timeElapsedA;
    public float timeElapsedB;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nearExit = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (nearExit)
        {
            timeElapsedB = 0;
            timeElapsedA += Time.deltaTime;
            float left = timeElapsedA / timeToA;
            float a = Mathf.Lerp(defaultA, toA, left);
            textExit.color = new Color(255, 255, 255, a);
            if (Input.GetKeyDown(KeyCode.E))
            {
                SceneManager.LoadScene("Transition1");
            }
        }
        if (!nearExit)
        {
            timeElapsedA = 0;
            timeElapsedB += Time.deltaTime;
            float left = timeElapsedB / timeToA;
            float a = Mathf.Lerp(toA, defaultA, left);
            textExit.color = new Color(255, 255, 255, a);
        }
    }

    public void setExit(bool condition)
    {
        nearExit = condition;
    }
}
