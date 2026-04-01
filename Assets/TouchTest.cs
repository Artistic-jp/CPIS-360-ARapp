using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements;

using TMPro;


public class TouchTest : MonoBehaviour
{

    public GameObject marsPopup;
    public GameObject earthPopup;

  

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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
                Debug.Log(hit.transform.name+ " : "+ hit.transform.tag);

                if (hit.transform.tag == "mars")
                {
                    Vector3 pos1 = hit.point;
                    pos1.y += 0.35f; 
                    pos1.z += 0.1f;
                    Instantiate(marsPopup, pos1, transform.rotation);


                    

                }

                 if (hit.transform.tag == "earth")
                {
                    Vector3 pos2 = hit.point;    
                    pos2.y += 0.35f;
                    pos2.z += 0.1f;
                    Instantiate(earthPopup, pos2, transform.rotation);

                 
                }


        if (hit.transform.tag == "marsInfo")
                {
                    Destroy(hit.transform.gameObject);
                }


        if (hit.transform.tag == "earthInfo")
                {
                    Destroy(hit.transform.gameObject);
                }

            }
        }
    }
}
