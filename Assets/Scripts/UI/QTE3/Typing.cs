using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Typing : MonoBehaviour
{
    bool enableGame;
    public Text textBox;
    bool cooldown;
    public string textToFill;
    int index = -1;
    void Start()
    {
        enableGame = true;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (enableGame)
        {
            if (Input.anyKeyDown)
            {
                index++;
                textBox.text = textBox.text + textToFill[index];
            }

        }
    }

    void StartGame()
    {
        enableGame = true;
    }

    
}
