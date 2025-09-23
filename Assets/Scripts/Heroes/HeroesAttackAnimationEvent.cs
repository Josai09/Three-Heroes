using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using UnityEngine;
public class HeroesAttack : MonoBehaviour
{
    private Hitbox hitbox;
    private Boss01 boss01;

    AggroManager aggroManager;
    Health _stats;

    GameObject _boss;

    BoxCollider2D _boxcolliderhitbox;

    Knockback_Hit _knockbackhit;

    Heroes _heroes;

    void Start()
    {
        hitbox = GetComponentInChildren<Hitbox>();

        boss01 = GameObject.Find("Demon").GetComponent<Boss01>();

        aggroManager = GameObject.Find("Manager").GetComponent<AggroManager>();

        _stats = GetComponentInParent<Health>();

        _boss = GameObject.FindGameObjectWithTag("Boss");

        _boxcolliderhitbox = GetComponent<BoxCollider2D>();

        _heroes = transform.root.GetComponent<Heroes>();

        if (_stats != null)
        {

            //Debug.Log("Handler found");

        }


    }

    // Called by Animation Event at the exact frame of impact
    /*public void OnEvent()
    {
        Debug.Log("Attack Event Triggered");

        Debug.Log("is boss inside value " + hitbox.IsBossInside());

        Debug.Log("#Attack Event Triggered");
        Debug.Log("#Hitbox reference: " + hitbox.GetInstanceID());
        Debug.Log("#is boss inside value " + hitbox.IsBossInside());


        if (hitbox.IsBossInside() == true)
        {
            boss01.BossDamaged();
        }
    }*/

    public void Update()
    {

    }

    public void OnEvent()
    {
        // Debug.Log("#Attack Event Triggered");


        if (_boxcolliderhitbox == null)
        {
            Debug.Log("Chimi");
        }


        StartCoroutine(DelayedDamageCheck());





    }

    private IEnumerator DelayedDamageCheck()
    {
        yield return new WaitForFixedUpdate(); // wait for physics step

        //Debug.Log("is boss inside value " + hitbox.IsBossInside());

        if (hitbox.IsBossInside())
        {
            boss01.BossDamaged(_stats._damagedealt);

            //AggroManager.Instance.TestDamageSource(transform.parent.gameObject);

            _stats.AddAggro();

            AggroManager.Instance.UpdateTargetByAggro();


        }
    }

    public void OnDisable()
    {

    }

    public void InvulnerableOn()
    {
        _stats._invulnarable = true;

        Debug.Log("Invulnarable " + _stats._invulnarable);

        _heroes.isLocked[0] = true;


    }

    public void InvulnerableOff()
    {
        //Debug.Log("Helaw");

        _stats._invulnarable = false;

        Debug.Log("Invulnarable " + _stats._invulnarable);

        _heroes.isLocked[0] = false;
    }

    public void SpecialSkillKnockback()
    {

        //Debug.Log("GUOL");

        StartCoroutine(DelayedDamageCheck());

        _knockbackhit = GetComponentInChildren<Knockback_Hit>();

        if (_knockbackhit != null)
        {
            Debug.Log("Knocback Hit Found");
        }

        _knockbackhit._specialskillactivation = true;

    }

    public void SpecialSkillKnockbackOff()
    {
        _knockbackhit._specialskillactivation = false;
    }




}
