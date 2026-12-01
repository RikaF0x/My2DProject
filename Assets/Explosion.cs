using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(PointEffector2D))]
public class Explosion : MonoBehaviour
{
    [SerializeField] private PointEffector2D myeffector;
    
    private void Awake()
    {
        myeffector.forceMagnitude = 0;
        
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        StartCoroutine(MyCoroutine());
        Debug.Log(collision.gameObject.name);
    }

    private IEnumerator MyCoroutine()
    {
        myeffector.forceMagnitude = 1000;
        yield return new WaitForSeconds(1);
        myeffector.forceMagnitude = 0;
    }
}
