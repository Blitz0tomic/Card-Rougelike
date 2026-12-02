using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    public float health = 100;
    public bool frozen = false;
    public float iceVulnerabilityMultiplier = 1.5f;

    public NavMeshAgent agent;

    public ElementType element;

    public GameObject cardPrefab;

    public bool burning = false;    
    private bool dead = false;
    
    public void Start()
    {
        agent = gameObject.GetComponent<NavMeshAgent>();
    }

    public void TakeDamage(float damage, ElementType AttackElement)
    {
        //take extra damage from ice attacks while already frozen
        if (AttackElement == ElementType.Ice && frozen)
        {
            damage = Mathf.RoundToInt(damage * iceVulnerabilityMultiplier);
        }
        health -= damage;
        if (health <= 0) 
        { 
            Die(); 
        }
    }

    public IEnumerator ApplyFreeze(float duration)
    {
        if (!frozen)
        {
            frozen = true;
            var tempSpeed = agent.speed;
            agent.speed /= 2f;
            yield return new WaitForSeconds(duration);
            frozen = false;
            agent.speed = tempSpeed;
        }
    }

    
    public IEnumerator ApplyBurn(float damagePerTick, float tickInterval, float duration)
    {
        if(!burning){
            burning = true;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                yield return new WaitForSeconds(tickInterval);
                TakeDamage(damagePerTick, ElementType.Fire);
                elapsed += tickInterval;
            }
            burning = false;
        }
    }

    private void Die()
    {
        if (dead)
        {
            return;
        }
        dead = true;
        Destroy(gameObject);
        DropCards();
    }

    private void DropCards()
    {
        List<string> pool = CardLibrary.DropPools[element];
        string id = pool[Random.Range(0, pool.Count)];
        Debug.Log("dropped " + id);
        GameObject clone = Instantiate(cardPrefab, transform.position, cardPrefab.transform.rotation);
        clone.GetComponentInChildren<TMP_Text>().text = CardFactory.Create(id).Name;
    }
}