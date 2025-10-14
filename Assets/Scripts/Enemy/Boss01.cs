using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Boss01 : MonoBehaviour
{
    // Start is called before the first frame update

    GameObject _target;

    [SerializeField]
    float _speed = 1;

    [SerializeField]
    int _bosshealth = 1000;

    Animator _spriteanimator;

    SpriteRenderer _spriterenderer;

    bool _isAttacking = false;

    HP _hpui;

    [SerializeField]
    float offset = 5;

    [SerializeField]
    float boss01defence;

    bool _isAttackCoroutineRunning = false;

    void Start()
    {
        //ngejer musuh (aggro sistem)
        //chip attack
        //Undodgeable Attack (AOE,Knockback,Donut AOE, Stack Marker)
        //bosshealth

        _spriteanimator = GetComponentInChildren<Animator>();

        _spriterenderer = GetComponentInChildren<SpriteRenderer>();

        _hpui = GetComponentInChildren<HP>();

        if (AggroManager.Instance.target == null)
        {

            GameObject[] heroes = GameObject.FindGameObjectsWithTag("Heroes");

            if (heroes.Length > 0)
            {

                AggroManager.Instance.target = heroes[0];

                Debug.Log("Target set to " + heroes[0].name);

            }
            else
            {

                Debug.Log("No tag heroes found");

            }

        }

        _target = AggroManager.Instance.target;


    }

    // Update is called once per frame
    void Update()
    {

        Target();

        TargetandMove();

        FliptoTarget();

        float distance = Vector3.Distance(_target.transform.position, this.transform.position);

        CheckDistance(distance);

        if (_isAttacking == true && _isAttackCoroutineRunning == false)
        {

            StartCoroutine(AttackRoll());

        }


    }

    public void Target()
    {

        _target = AggroManager.Instance.target;

        
        
    }

    public void TargetandMove()
    {

        if (_target == null)
        {
            Debug.Log("No Target");
        }

        if (_isAttacking == true)
        {
            _spriteanimator.SetBool("Walk", false);

            return;
        }

        else if (_isAttacking == false)
        {

            float distancetarget = Vector3.Distance(_target.transform.position, this.transform.position);

            AnimatorStateInfo stateInfo = _spriteanimator.GetCurrentAnimatorStateInfo(0);

            if (stateInfo.IsName("Attack") || stateInfo.IsName("AOE_attack") || stateInfo.IsName("AOE_position") || stateInfo.IsName("AOE_donut") || stateInfo.IsName("Knockbak_attack") && stateInfo.normalizedTime < 1.0f)
            {

                return;

            }

            else
            {

                Vector2 stopPos = new Vector2(_target.transform.position.x + offset * Mathf.Sign(transform.position.x - _target.transform.position.x), _target.transform.position.y);

                //move towards that position
                transform.position = Vector2.MoveTowards(transform.position, stopPos, _speed * Time.deltaTime);

                //Debug.Log("Boss pos: " + transform.position + " Stop pos: " + stopPos);

                MoveAnimation(distancetarget);

            }

        }

    }

    private void MoveAnimation(float distance)
    {


        //TESTING TESTING TESTING
        /*if (distance > 0)
        {

            _spriteanimator.SetBool("Walk", true);

            //_isAttacking = false;

        }
        else if (distance == 0)
        {

            _spriteanimator.SetBool("Walk", false);

            //_isAttacking = true;

        }
        //TESTING TESTING TESTING*/



        if (distance > offset + 0.05)
        {

            _spriteanimator.SetBool("Walk", true);

        }
        else
        {

            _spriteanimator.SetBool("Walk", false);


        }

        //Debug.Log($"distanceX={distance}, Walk={_spriteanimator.GetBool("Walk")}, Attacking={_isAttacking}");


    }

    private void FliptoTarget()
    {

        if (_target.transform.position.x > this.transform.position.x)
        {

            _spriterenderer.flipX = true;

        }
        else
        {

            _spriterenderer.flipX = false;

        }

    }

    IEnumerator AttackRoll()
    {
        _isAttackCoroutineRunning = true;

        float elapsed = 0f;

        Debug.Log("Elapsed " + elapsed);

        float phaseTime = 100f;


        while (elapsed < phaseTime)
        {
            _spriteanimator.SetTrigger("6");

            yield return WaitForAnimation("Attack");

            elapsed += 1;

        }

        yield return new WaitForSeconds(1.0f);

        int RandomNumber = Random.Range(1, 4);

        if (RandomNumber == 1)
        {

            _spriteanimator.SetTrigger("1");

            yield return WaitForAnimation("AOE_attack");

        }

        else if (RandomNumber == 2)
        {

            _spriteanimator.SetTrigger("2");

            yield return WaitForAnimation("AOE_position");

        }

        else if (RandomNumber == 3)
        {

            _spriteanimator.SetTrigger("3");

            yield return WaitForAnimation("AOE_donut");

        }

        else if (RandomNumber == 4)
        {

            _spriteanimator.SetTrigger("4");

            yield return WaitForAnimation("Knockback_attack");

        }

        _isAttackCoroutineRunning = false;


    }

    IEnumerator WaitForAnimation(string stateName)
    {
        while (!_spriteanimator.GetCurrentAnimatorStateInfo(0).IsName(stateName))

            yield return null;

        AnimatorStateInfo stateInfo = _spriteanimator.GetCurrentAnimatorStateInfo(0);

        while (stateInfo.normalizedTime < 1f)
        {
            yield return null;

            stateInfo = _spriteanimator.GetCurrentAnimatorStateInfo(0);

        }
        
    }

    public void CheckDistance(float distance)
    {
        if (distance > offset + 0.01)
        {
            _isAttacking = false;
        }
        else
        {
            _isAttacking = true;
        }
    }

    public void BossDamaged(float damagefromheroes)
    {
        if (_bosshealth > 0)
        {

            float totaldamagetaken = damagefromheroes * (10f / (10f + boss01defence));

            int _finaldamage = Mathf.Max(1, Mathf.RoundToInt(totaldamagetaken));

            Debug.Log("Damage " + damagefromheroes);

            //_bosshealth--;

            _bosshealth = _bosshealth - _finaldamage;

            _hpui.UpdateHealth(_bosshealth);

            Debug.Log("Boss Health " + _bosshealth);
        }

    }

    public void BossPower(GameObject detectedobject)
    {

        Debug.Log("Object yang didetect" + detectedobject);

        Value skillvalue = detectedobject.GetComponent<Value>();

        Debug.Log("Skill Value " + skillvalue.damage);

        

    }

}
