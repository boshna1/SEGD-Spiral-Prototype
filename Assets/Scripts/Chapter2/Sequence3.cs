using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using UnityEngine.Playables;

public class Sequence3 : MonoBehaviour
{
    float timeElapsed;
    bool checkerTime = true;
    Drag drag;
    int holderTotal;
    public int holderHave;
    public DragButtonHolder[] holders = new DragButtonHolder[3];
    bool QTEActive;
    public GameObject panel;
    int tempInt;
    [SerializeField] GameObject text;
    [SerializeField] GameObject timeline2;
    [SerializeField] GameObject timeline1;
    [SerializeField] GameObject vignette;
    [SerializeField] GameObject timer;
    [SerializeField] GameObject timer2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        checkerTime = true;
        QTEActive = true;
        holders = Object.FindObjectsByType<DragButtonHolder>(FindObjectsSortMode.None);
        drag = GetComponent<Drag>();
        foreach (DragButtonHolder target in holders)
        {
            holderTotal++;
        }
    }
     
    // Update is called once per frame
    void Update()
    {
        if (QTEActive)
        { 
        timeElapsed += Time.deltaTime;
        if (timeElapsed >= 4)
        {
            DragButton temp = drag.SpawnQTE1Element();
            float random1 = Random.Range(-600, 600);
            float random2 = Random.Range(-600, 600);
            temp.GetComponent<RectTransform>().localPosition = temp.GetComponent<RectTransform>().localPosition + new Vector3(random1, random2, 0);
            timeElapsed = 0;

        }
        if (holderHave >= 3)
        {
                text.SetActive(true);
                Debug.Log("+3");
                QTEActive = false;
                panel.SetActive(false);
                GameObject[] temp = GameObject.FindGameObjectsWithTag("DragButton");
                foreach (GameObject button in temp)
                {
                    Destroy(button);
                }
                timeline1.SetActive(false);
                timeline2.GetComponent<PlayableDirector>().Play();
                vignette.SetActive(false);
                timer.SetActive(false);
                timer2.SetActive(false);
                
        }
        }
    }
}
