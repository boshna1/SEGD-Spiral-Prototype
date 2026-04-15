using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Spam : MonoBehaviour
{
    bool enableGame;
    public float barValue;
    public Slider barSlider;
    public float barInterval;
    bool cooldown;
    public float barRate;
    public float barLimit;
    public float barMax;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enableGame = true;
        barSlider.maxValue = barMax;
    }

    // Update is called once per frame
    void Update()
    {
        if (enableGame)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (!cooldown)
                {
                    barValue -= barInterval;
                    StartCoroutine(CooldownRoutine());
                }
            }
            barValue += barRate * Time.deltaTime;
            barSlider.value = barValue;
        }
    }

    void StartGame()
    {
        enableGame = true;
    }

    IEnumerator CooldownRoutine()
    {
        cooldown = true;
        yield return new WaitForSeconds(0.1f);
        cooldown = false;
    }
}
