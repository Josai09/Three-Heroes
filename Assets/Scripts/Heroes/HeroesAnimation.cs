using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroesAnimation : MonoBehaviour
{

    Animator _childrenanimator;

    SpriteRenderer _spriteRenderer;

    RangeAutoAttack _rangeAutoAttack;

    [SerializeField]
    GameObject _specialskill;

    [SerializeField]
    float _specialskillactivatetime;

    [SerializeField]
    float _specialskilldisabletime;



    // Start is called before the first frame update
    void Start()
    {

        _childrenanimator = GetComponentInChildren<Animator>();

        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();


        if (_specialskill != null)
        {
            //            Debug.Log("Special Skill found");

            _specialskill.SetActive(false);

        }

        if (_childrenanimator != null)
        {

//            Debug.Log("Children Animator Found");

        }

        _rangeAutoAttack = GetComponentInChildren<RangeAutoAttack>();

        if (_rangeAutoAttack != null)
        {

//            Debug.Log("Range Auto Attack Found");

        }



    }

    // Update is called once per frame
    void Update()
    {
        

    }

    public void Move(float move, float side)
    {

        _childrenanimator.SetFloat("Move", Math.Abs(move));

        if (side < 0)
        {

            _spriteRenderer.flipX = true;

        }
        else if (side > 0)
        {

            _spriteRenderer.flipX = false;

        }


    }

    public void SkillJ()
    {

        _childrenanimator.SetTrigger("J");


    }

    public void SkillK()
    {
        Debug.Log("hey");

        _childrenanimator.SetTrigger("K");

        if (_specialskill != null)
        {
            Debug.Log("Skill K true");

            StartCoroutine(EnableandDisable());

            _childrenanimator.SetBool("Blocker", true);


        }




    }

    public void AttackOnce()
    {

        _childrenanimator.SetTrigger("Once");
    }

    public void AutoAttack()
    {

        _childrenanimator.SetBool("Autoattack", true);


    }

    public void AutoAttackCancel()
    {
        _childrenanimator.SetBool("Autoattack", false);

    }

    public void FlipTrue()
    {

        _spriteRenderer.flipX = true;

    }

    public void FlipFalse()
    {

        _spriteRenderer.flipX = false;

    }

    IEnumerator EnableandDisable()
    {
        yield return new WaitForSeconds(_specialskillactivatetime);

        _specialskill.SetActive(true);

        yield return new WaitForSeconds(_specialskilldisabletime);

        _specialskill.SetActive(false);

        _childrenanimator.SetBool("Blocker", false);



    }

}
