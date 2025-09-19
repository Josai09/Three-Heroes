using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Knockback_Hit : MonoBehaviour
{
      // Start is called before the first frame update

    Rigidbody2D _rigidbodyhitbox;

    Rigidbody2D _rigidbodyboss;

    [SerializeField]
    float knockbackforce = 10f;

    bool knockback = false;

    Transform _bossposition;

    public bool _specialskillactivation = false;


    public void Start()
    {

        _rigidbodyhitbox = GetComponent<Rigidbody2D>();

        if (_rigidbodyhitbox != null)
        {
            Debug.Log("Rigid Body Found HHHH");
        }

        _rigidbodyboss = GameObject.FindWithTag("Boss").GetComponent<Rigidbody2D>();

        _bossposition = GameObject.FindWithTag("Boss").transform;

        Debug.Log("Special Skill Activation" + _specialskillactivation);


    }

    /*    public void FixedUpdate(){

            if(knockback == true){

                _rigidbodyhitbox.velocity = Vector3.zero;

                ApplyKnockBack();
            }

        }*/

    public void Update()
    {

        if (_bossposition.position.x > this.gameObject.transform.position.x)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        

    }

    public void OnTriggerEnter2D(Collider2D other)
    {

        if (other.gameObject.tag == "Boss" && _specialskillactivation == true) 
        {

            knockback = true;

            Debug.Log("TRUE SOUL");

            ApplyKnockBack();

            Debug.Log("Knockback stat " + _specialskillactivation);
        }

        
        
    }


    void ApplyKnockBack(){

        Vector2 direction = (_rigidbodyboss.position - _rigidbodyhitbox.position).normalized;

        _rigidbodyboss.velocity = Vector2.zero;

        _rigidbodyboss.AddForce(direction * knockbackforce, ForceMode2D.Impulse);

        Invoke(nameof(ResetKnockback), 1f);

    }

    private void ResetKnockback(){

        knockback = false;

        Debug.Log("Knockback False");

    }


}


