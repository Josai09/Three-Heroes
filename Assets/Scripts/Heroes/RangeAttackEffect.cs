using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class RangeAttackEffect : MonoBehaviour
{
    GameObject boss;

    Vector3 _moveDir;

    Boss01 bossScript;

    Health _stat;

    [SerializeField]
    public float rangedamage;
    void Start()
    {

        Destroy(this.gameObject, 5.0f);

        boss = GameObject.FindGameObjectWithTag("Boss");

        bossScript = boss.GetComponent<Boss01>();

        _stat = GetComponentInParent<Health>();

        if (boss != null)
        {
            Debug.Log("Boss Found");
        }

        if (_stat != null)
        {
            Debug.Log("Stat Found");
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

            Debug.Log("Ini Penykait apa lagi sih");

            _stat.AddAggro();

            AggroManager.Instance.UpdateTargetByAggro();

            Destroy(this.gameObject);

            bossScript?.BossDamaged(rangedamage);

        }
        
    }
}
