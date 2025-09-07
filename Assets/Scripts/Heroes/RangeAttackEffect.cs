using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RangeAttackEffect : MonoBehaviour
{
    GameObject boss;

    Vector3 _moveDir;
    void Start()
    {

        Destroy(this.gameObject, 5.0f);

        boss = GameObject.FindGameObjectWithTag("Boss");

        if (boss != null)
        {
            Debug.Log("Boss Found");
        }
        
           if (boss != null)
        {
            _moveDir = (boss.transform.position.x > transform.position.x)
                ? Vector3.right 
                : Vector3.left;
        }
        else
        {
            _moveDir = Vector3.right;
        }

    }
    void Update()
    {
        transform.Translate(_moveDir * 3 * Time.deltaTime );
        
    }
}
