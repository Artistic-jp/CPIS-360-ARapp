using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using JetBrains.Annotations;

public class UIandSound : MonoBehaviour
{


    public TMP_Text infoBox;
    public float FontSize = 16f;
    public float FontSize1 = 14f;
    public float FontSize3 = 12f;

    public AudioClip Marsclip1;
    public AudioClip Marsclip2;
    public AudioClip Marsclip3;

    public AudioClip Earthclip1;
    public AudioClip Earthclip2;
    public AudioClip Earthclip3;

    AudioSource audio;

    string UIState = "Void";
    int infoID = 1;

    string marsText1 = "Mars, the fourth planet from the Sun, is often referred to as the Red Planet due to its reddish appearance caused by iron oxide rust on its surface.";
    string marsText2 = "It has a thin atmosphere composed mostly of carbon dioxide, with traces of nitrogen and argon. Most colder than Earth\n It has the largest volcano in the solar system, Olympus Mons, which stands at a towering height of 22 kilometers (13.6 miles) and is about 600 kilometers (373 miles) in diameter.\n" +
        "It also has a massive and deep canyon called Valles Marineris, which stretches over 4,000 kilometers (2,500 miles) and reaches depths of up to 7 kilometers (4.3 miles), making it the largest canyon in the solar system.";
    string marsText3 = "Scientists study Mars closely because it may have once had liquid water and could have supported microbial life in the past.";


    string earthText1 = "Earth, the third planet from the Sun, is the only known planet to support life.\n It has a diverse range of ecosystems and climates, with a rich variety of flora and fauna. \n\nEarth's surface is covered by about 71% water, with the remaining 29% consisting of continents and islands.";
    string earthText2 = "It has a protective atmosphere composed mainly of Nitrogen (about 78%) and Oxygen (about 21%), which helps regulate temperature and shield life from harmful radiation.\n\n the rest are Argon (about 0.9%) and Trace Gases (about 0.1%)";
    string earthText3 = "Earth rotates on its axis once every 24 hours, causing day and night, and orbits the Sun once every 365.25 days, creating the seasons.\r\n\r\nWhile this movement seems perfectly consistent, Earth actually wobbles slightly like a spinning top as it rotates. This 23.5° tilt is the real secret behind our seasons; it ensures that different parts of the planet get varying amounts of heat throughout the year, which is why we have distinct times for planting and harvesting crops.";


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Pressed primary button");

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;


            if (Physics.Raycast(ray, out hit, 100))
            {
                Debug.Log("Hit");
                Debug.Log(hit.transform.name + " : " + hit.transform.tag);

             
                if (hit.transform.tag == "mars")
                {
                    if (audio.isPlaying == true)
                    {
                        audio.Stop();
                    }

                    UIState = "Mars";
                    infoID = 1;
                    infoBox.fontSize = FontSize;
                    infoBox.text = marsText1;
                    audio.PlayOneShot(Marsclip1, 1f);

                }

                if (hit.transform.tag == "earth")
                {
                    if (audio.isPlaying == true)
                    {
                        audio.Stop();
                    }

                    UIState = "Earth";
                    infoID= 1;
                    infoBox.fontSize = FontSize;
                    infoBox .text = earthText1;
                    audio.PlayOneShot(Earthclip1, 1f);
                }

                if (hit.transform.tag == "marsinfo")
                {
                    Destroy(hit.transform.gameObject);
                    infoBox.text = "Select a Planet";
                    UIState = "Void";
                }
                if (hit.transform.tag == "earthinfo")
                {
                    Destroy(hit.transform.gameObject);
                    infoBox.text = "Select a Planet";
                    UIState = "Void";
                }
            }
        }
    }


    public void nextButton()
    {
        if (audio.isPlaying == true)
        {
            audio.Stop();
        }

        if (UIState == "Mars")
        {
            switch (infoID)
            {
                case (1):
                    infoID = 2;
                    infoBox.fontSize = FontSize1;
                    infoBox.text = marsText2;
                    audio.PlayOneShot(Marsclip2, 1f);
                    break;
                    
                case (2): 
                    infoID = 3;
                    infoBox.fontSize = FontSize;
                    infoBox.text = marsText3;
                    audio.PlayOneShot(Marsclip3, 1f);
                    break ;
             
                default:
                    break;

            }
        }
        if (UIState == "Earth") 
        {

            switch (infoID)
            {
                case (1):
                    infoID= 2;
                    infoBox.fontSize = FontSize;
                    infoBox.text = earthText2;
                    audio.PlayOneShot(Earthclip2, 1f);
                    break;

                case (2):
                    infoID = 3;
                    infoBox.fontSize = FontSize1;
                    infoBox.text = earthText3;
                    audio.PlayOneShot(Earthclip3, 1f);
                    break;
                
                default: 
                    break;

            }
         }
    }

    public void onclickbutton ()
    {
        if (audio.isPlaying == true)
        {
            audio.Stop();
        }
        infoBox.text = "Select a Planet";
        UIState = "Void";
    }
}