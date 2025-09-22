using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Healing : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField] float baseRadius = 0.5f;
    //float base radius ada potential bug karen sprite ngga scale 1:1
    Health _stat;

    float counter;

    HP _hpui;

    int _newhealth;


    void Start()
    {

        //_hpui = GameObject.Find("Canvas_HP_Hero").GetComponentInChildren<HP>();
        


    }

    // Update is called once per frame
    void Update()
    {
        float worldRadius = Mathf.Floor(baseRadius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y));

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, worldRadius);

        foreach (var hit in hits)
        {
            if (hit.CompareTag("Heroes"))
            {
                Debug.Log("Hit wadow " + hit.name + " with radius " + worldRadius);

                _stat = hit.GetComponent<Health>();

                _hpui = hit.GetComponentInChildren<HP>();

                if (_stat != null)
                {
                    Debug.Log(hit.name + " Stat Found");

                    _stat._healcountercircle += Time.deltaTime;

                    if (_stat._healcountercircle >= 1f)
                    {
                        _newhealth = _stat._health += 1;

                        _stat._healcountercircle = 0f;

                        _hpui.UpdateHealth(_newhealth);

                        Debug.Log(hit.name + "health = " + _stat._health);
                    }

                }



            }
        }



    }

   
}
