using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.AdaptivePerformance;

public class DragButton : MonoBehaviour, IPointerDownHandler
{
    Button button;
    Drag drag;
    public DragButtonHolder currentHolder;
    GameObject canvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        drag = GameObject.FindAnyObjectByType<Drag>();
        canvas = GameObject.FindGameObjectWithTag("MainCanvas");
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.SetParent(canvas.transform);
         drag.SetElement(this);
    }

    public void SetHolder(DragButtonHolder holder)
    {
        currentHolder = holder;
    }

    public DragButtonHolder GetHolder()
    {
        return currentHolder;
    }
}
