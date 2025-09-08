using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RangeAttackEffect : MonoBehaviour
{
    GameObject boss;

    Vector3 _moveDir;

    Boss01 bossScript;
    void Start()
    {

        Destroy(this.gameObject, 5.0f);
        boss = GameObject.FindGameObjectWithTag("Boss");
        bossScript = boss.GetComponent<Boss01>();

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

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Boss")
        {
            Destroy(gameObject);
            bossScript?.BossDamaged();
        }
        
    }
}
