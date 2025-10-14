using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectedUI : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    public GameObject[] uiObjects;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    
    public void ShowOnly(int index)
    {

        for (int i = 0; i < uiObjects.Length; i++)
        {

            if (i == index)
            {

                uiObjects[i].SetActive(true);

            }

            else
            {

                uiObjects[i].SetActive(false);

            }

            

        }
    }
}
