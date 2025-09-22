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

    private bool isOnCooldown = false;

    [SerializeField]
    private float kCooldownTime = 5f;

    [SerializeField]
    GameObject UI;

    SpriteRenderer _spriterendererui;


    // Start is called before the first frame update
    void Start()
    {

        _childrenanimator = GetComponentInChildren<Animator>();

        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        _spriterendererui = UI.GetComponent<SpriteRenderer>();

        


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
        if (isOnCooldown) return;

        Debug.Log("hey");

        _childrenanimator.SetTrigger("K");

        if (_specialskill != null)
        {
            Debug.Log("Skill K true");

            StartCoroutine(EnableandDisable());

            _childrenanimator.SetBool("Blocker", true);

            StartCoroutine(KCooldown());

            //StartCoroutine(ReadyFalse());

        }




    }

    private IEnumerator KCooldown()
    {
        isOnCooldown = true;

        Debug.Log("Cooldown started");

        yield return new WaitForSeconds(kCooldownTime);

        isOnCooldown = false;

        Debug.Log("Cooldown finished, K ready again");

        _spriterendererui.color = new Color32(0x29, 0x86, 0xCC, 0xFF);
            

        
    
    }

    public void CooldownSign()
    {

        if (isOnCooldown == true)
        {
            _spriterendererui.color = new Color32(211,41,15, 255);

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
