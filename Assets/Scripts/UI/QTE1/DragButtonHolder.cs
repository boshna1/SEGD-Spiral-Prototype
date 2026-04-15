using UnityEngine;

public class DragButtonHolder : MonoBehaviour
{
    DragButton currentButton;
    public bool hasButton;
    Sequence3 s3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (GameObject.FindGameObjectWithTag("Sequence3"))
        {
            s3 = GameObject.FindGameObjectWithTag("Sequence3").GetComponent<Sequence3>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void SetButton(DragButton button)
    {
        currentButton = button;
        button.transform.position = transform.position;
        hasButton = true;
        if (s3 != null)
        {
            s3.holderHave++;
        }
        
    }

    public void RemoveButton()
    {
        currentButton = null;
        hasButton = false;
        if (s3 != null)
        {
            s3.holderHave--;
        }
        
    }

    public bool GetHasButton()
    {
        return hasButton;
    }
}
