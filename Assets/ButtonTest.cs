using UnityEngine;
using System.Collections;
using System.Collections.Generic;

using TMPro;

public class ButtonTest : MonoBehaviour
{

    public TMP_Text text;
    public float FontSize = 36f;
    public TMP_FontAsset Font;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void OnButtonClick()
    {

        text.font = Font;        // set a TMP font asset
        text.fontSize = FontSize;
        text.text = "The Planets";
        Debug.Log("Button Clicked!");

    }
}