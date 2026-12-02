using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Explosion : MonoBehaviour
{
    [SerializeField] private GameObject myExpEff;   
    [SerializeField] private Collider2D myCol;
    private bool activeExplos = false;
    private void Awake()
    {
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("?adsafsalkll");
        if (collision.gameObject.CompareTag("Player") && !activeExplos)
        {
            StartCoroutine(MyCoroutine());
        }
    }
    private IEnumerator MyCoroutine()
    {
        GameObject summonedExpl = Instantiate(myExpEff, transform);
        Debug.Log("ehh");
        if (summonedExpl.TryGetComponent(out PointEffector2D thisEffector))
        {
            Debug.Log("ehh2");
            thisEffector.forceMagnitude = 1000;
            activeExplos = true;
            yield return new WaitForSeconds(0.1f);
            Destroy(summonedExpl);
            activeExplos = false;
        }
        else
        {
            yield return new WaitForSeconds(5);
        }
    }
}
