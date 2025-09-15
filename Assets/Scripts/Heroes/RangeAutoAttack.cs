using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class RangeAutoAttack : MonoBehaviour
{
    [SerializeField]
    GameObject bullet;

    /*[SerializeField]
    float xOffset = 2.0f;
    [SerializeField]
    float xOffsetFlipTrue = 0;*/

    [SerializeField]
    float xOffset;

    GameObject boss;

    public void Start()
    {
        boss = GameObject.FindGameObjectWithTag("Boss");
    }

    public void Update()
    {
        if (boss != null)
        {
//            Debug.Log("Boss Found");
        }

        if (boss.transform.position.x > this.transform.position.x)
        {
            xOffset = 2.0f;
        }
        else if (boss.transform.position.x < this.transform.position.x)
        {

            xOffset = -2.0f;

        }
        
    }
    public void RangeAttack()
    {

//        Debug.Log("Auto Attack Accessed");

        Vector3 parentposition = transform.parent.position;

        Vector3 spawnposition = new Vector3(parentposition.x + xOffset, parentposition.y, 0);

        Instantiate(bullet, spawnposition, Quaternion.identity,transform);


    }

 
}
