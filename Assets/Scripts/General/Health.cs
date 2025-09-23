using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Health : MonoBehaviour
{
    [SerializeField]
    public int _health;

    [SerializeField]
    int _skillpoint;
    // Start is called before the first frame update
    [SerializeField]
    public int _damagedealt;

    public int _aggropoints = 0;

    [SerializeField]
    public int _basedaggroperhit;

    [SerializeField]
    public bool _invulnarable = false;

    HP _hpui;

    public float _healcountercircle = 0f;

    [SerializeField]
    public int defence;


    public void Start()
    {

        _hpui = GetComponentInChildren<HP>();

        if (_hpui == null)
        {
            Debug.Log("HP UI Found");
        }


    }

    // Update is called once per frame
    public void Update()
    {



    }

    public void Damage()
    {

        if (_health > 0)
        {

            _health--;

            if (_hpui != null)
            {

                _hpui.UpdateHealth(_health);

            }



            Debug.Log(this.gameObject.name + "Damaged, Remaining Health " + _health);

        }

        else if (_health == 0)
        {

            Debug.Log(this.gameObject.name + "is Dead");
        }


    }

    public void AddAggro()
    {

        _aggropoints += _basedaggroperhit;

        Debug.Log("Aggropointsnya adalah " + _aggropoints + "dari gameobject " + this.gameObject);



    }

    public void DamageAlgorithm(int value)
    {
        if (_health > 0)
        {

            float dmg = value * (10f / (10f + defence));

            int _finaldamage = Mathf.Max(1, Mathf.RoundToInt(dmg));
            
            _health = _health - _finaldamage;
            

            if (_hpui != null)
            {

                _hpui.UpdateHealth(_health);

            }



            Debug.Log(this.gameObject.name + "Damaged Algorithm, Remaining Health " + _health);

        }
        


    }
}
