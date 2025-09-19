using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HP : MonoBehaviour
{
    TextMeshProUGUI _textmeshpro;

    int kentut;
    // Start is called before the first frame update
    void Start()
    {

        _textmeshpro = GetComponentInChildren<TextMeshProUGUI>();



    }

    // Update is called once per frame
    void Update()
    {


    }

    public void UpdateHealth(int _health)
    {

        string healthstring = _health.ToString();

        _textmeshpro.text = healthstring;
        

    }
}
