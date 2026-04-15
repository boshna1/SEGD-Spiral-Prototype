using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class Drag : MonoBehaviour
{

    public EventSystem es;
    public bool hasElement = false;
    DragButton button;
    public DragButton buttonPrefab;
    [SerializeField] Canvas canvas;
    PointerEventData pointerData;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pointerData = new PointerEventData(es);
       
    }

    // Update is called once per frame
    void Update()
    {
        pointerData.position = Input.mousePosition;
        if (hasElement)
        {
            button.transform.position = Input.mousePosition;
        }
        if (Input.GetMouseButtonUp(0))
        {
            if (hasElement)
            {
                List<RaycastResult> results = new List<RaycastResult>();
                es.RaycastAll(pointerData, results);
                foreach (RaycastResult result in results)
                {
                    Debug.Log(result);
                    if (result.gameObject.TryGetComponent<DragButtonHolder>(out DragButtonHolder holder))
                    {
                        if (!result.gameObject.GetComponent<DragButtonHolder>().GetHasButton())
                        {
                            button.transform.SetParent(result.gameObject.transform);
                            button.SetHolder(result.gameObject.GetComponent<DragButtonHolder>());
                            button.GetHolder().SetButton(button);
                            button.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
                        }                   
                    }
                }
                RemoveElement();
                results.Clear();
            }                
        }
    }

    public void SetElement(DragButton button)
    {
        this.button = button;
        hasElement = true;
        this.button.GetHolder().RemoveButton();
        this.button.SetHolder(null);
    }
    
    public void RemoveElement()
    {
        hasElement = false;
        button = null;
    }

    public DragButton SpawnQTE1Element()
    {
        return Instantiate(buttonPrefab, canvas.transform, false);
    }
}
