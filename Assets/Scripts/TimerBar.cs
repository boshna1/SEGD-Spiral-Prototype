using UnityEngine;
using UnityEngine.UI;

public class TimerBar : MonoBehaviour
{
    public Slider timeSlider;
    public float maxTime;
    public float currentTime;
    bool enableTimer;
    Animator animator;
    public int modifier;
    public float endTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeSlider.maxValue = maxTime;
        enableTimer = true;
        animator = GameObject.FindWithTag("Timer").GetComponent<Animator>();
        FadeBar();
    }

    // Update is called once per frame
    void Update()
    {
        if (enableTimer && currentTime != endTime)
        {
            currentTime += modifier * Time.deltaTime;
            timeSlider.value = currentTime;
        }    
    }

    public void FadeBar()
    {
        animator.SetTrigger("FadeTrigger");
    }
}
