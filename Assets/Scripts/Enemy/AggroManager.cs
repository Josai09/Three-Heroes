using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AggroManager : MonoBehaviour
{

    public static AggroManager Instance;

    public List<GameObject> heroes = new List<GameObject>();

    public GameObject target;

    Health _healthhandler;

    Boss01 boss01;

    MirrorHandlerPolygon _mirrorhandlerpolygon;

    private List<GameObject> sortedheroes = new List<GameObject>();

    [SerializeField]
    public float _addaggrotimer;

    [SerializeField]
    public float _resetaggrotimer;

    void Awake()
    {
        Instance = this;

    }
    void Start()
    {

        boss01 = GameObject.Find("Demon").GetComponent<Boss01>();

        heroes = GameObject.FindGameObjectsWithTag("Heroes").ToList();

        _mirrorhandlerpolygon = GameObject.Find("Demon").GetComponentInChildren<MirrorHandlerPolygon>();

        if (_mirrorhandlerpolygon != null)
        {

            Debug.Log("Mirror Handler Polygon Found");

        }

        Debug.Log("Start Timer");

        StartCoroutine(TimerLoopAddAggro());

        StartCoroutine(TimerLoopResetAggro());

    }

    public void TestDamageSource(GameObject source)
    {

        _healthhandler = source.GetComponent<Health>();

        //int aggropoint = _healthhandler._aggropoints;

        Debug.Log("Source of damage " + source.name);

        target = source;

        //boss01.TargetandMove(target);

        Debug.Log("target" + target);

        //Debug.Log("Aggro points " + aggropoint);

    }

    public void UpdateTargetByAggro()
    {

        if (heroes.Count == 0) return;

        sortedheroes = heroes.OrderByDescending(h => h.GetComponent<Health>()._aggropoints).ToList();

        target = sortedheroes[0];

        Debug.Log("New target is " + target.name + " with aggro " + target.GetComponent<Health>()._aggropoints);

        if (_mirrorhandlerpolygon != null)
        {

            _mirrorhandlerpolygon.SetTarget(target);

        }

        int randomIndex = Random.Range(1, 3);



    }

    IEnumerator TimerLoopAddAggro()
    {

        while (true)
        {

            yield return new WaitForSeconds(_addaggrotimer);

            AddAggro();

        }


    }

    IEnumerator TimerLoopResetAggro()
    {
          while (true)
        {

            yield return new WaitForSeconds(_resetaggrotimer);

            //Debug.Log("End Timer + random is " + randomrandom);

            UpdateTargetByAggro();

            Reset();

            

        }
        
    }

    public void AddAggro()
    {

        int oneortwo = Random.Range(1, 3);

        var hero = sortedheroes[oneortwo];

        hero.GetComponent<Health>()._aggropoints += 1000;

        Debug.Log(hero.name + " gained +1000 aggro!");

        UpdateTargetByAggro();


    }

    public void Reset()
    {

        /*var hero = sortedheroes[0];
        var hero1 = sortedheroes[1];
        var hero2 = sortedheroes[2];

        hero.GetComponent<Health>()._aggropoints = 0;
        hero1.GetComponent<Health>()._aggropoints = 0;
        hero2.GetComponent<Health>()._aggropoints = 0;*/

        foreach (var h in sortedheroes)

            h.GetComponent<Health>()._aggropoints = 0;

        Debug.Log("Reset");

        

    } 


}
