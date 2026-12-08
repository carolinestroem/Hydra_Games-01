using NUnit.Framework;
using System.Collections;
using System.Security.Claims;
using UnityEngine;
using UnityEngine.AI;

public class Granny : MonoBehaviour
{
    [SerializeField]
    private Playercontroller playerController;

    [Header("Movement Settings")]
    [SerializeField]
    private Rigidbody2D rb;
    [SerializeField]
    private NavMeshAgent agent;
    [SerializeField]
    private float moveSpeed;

    [Header("Detection Settings")]
    [SerializeField]
    private Transform playerTransform;
    [SerializeField]
    private float detectionRange;
    [SerializeField]
    private float attackRange;

    private bool playerDetected = false;
    private bool isAttacking = false;

    [Header("Attack Settings")]
    [SerializeField]
    private float timeBeforeAttack;
    [SerializeField]
    private GameObject attackHitbox;
    [SerializeField]
    private float attackHitbixDistance;
    [SerializeField]
    private float attackWaitTime;
    private bool canAttack = true;
    [SerializeField]
    private GameObject[] grannyAttackSFX;

    [Header("Health And Damage")]
    [SerializeField]
    private float maxHealth;
    private float currentHealth;
    [SerializeField]
    private float damageKnockback;
    [SerializeField]
    private float knockbackDecay;
    [SerializeField]
    private GameObject damageEffect;

    private Vector2 knockbackVelocity;

    private void Start()
    {
        currentHealth = maxHealth;

        agent.updatePosition = false;
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        agent.speed = moveSpeed;
    }

    private void Update()
    {
        Vector2 directionToPlayer = (playerTransform.position - transform.position).normalized;

        Debug.DrawRay(transform.position, directionToPlayer * detectionRange, Color.red);
        RaycastHit2D hit = Physics2D.Raycast(transform.position, directionToPlayer, detectionRange, ~LayerMask.GetMask("Enemy"));

        if (hit.collider != null && hit.collider.CompareTag("Player"))
        {
            playerDetected = true;
        }

        if (playerDetected && !isAttacking)
        {
            agent.destination = playerTransform.position;
            float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

            if (distanceToPlayer <= attackRange && canAttack)
            {
                agent.isStopped = true;
                StartCoroutine(Attack());
            }
            else
            {
                agent.isStopped = false;
            }
        }
    }

    private void FixedUpdate()
    {
        Vector2 movementVelocity = Vector2.zero;

        agent.nextPosition = transform.position;

        if (playerDetected && !isAttacking)
        {
            Vector3 desiredVelocity = agent.desiredVelocity;
            movementVelocity = new Vector2(desiredVelocity.x, desiredVelocity.y);
        }

        rb.linearVelocity = movementVelocity + knockbackVelocity;

        knockbackVelocity = Vector2.MoveTowards(knockbackVelocity, Vector2.zero, knockbackDecay * Time.fixedDeltaTime);
    }

    public void TakeDamage(int damage, Vector2 playerPos)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 knockbackDirection = ((Vector2)transform.position - playerPos).normalized;
        knockbackVelocity = knockbackDirection * damageKnockback;

        Instantiate(damageEffect, transform.position, Quaternion.Euler(0, 0, -Mathf.Atan2(knockbackDirection.y, knockbackDirection.x) * Mathf.Rad2Deg + 90));
    }

    private IEnumerator Attack()
    {
        isAttacking = true;
        canAttack = false;
        agent.isStopped = true;

        attackHitbox.SetActive(true);

        Vector2 direction = playerTransform.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        direction.Normalize();

        attackHitbox.transform.position = transform.position;
        attackHitbox.transform.rotation = Quaternion.Euler(0, 0, angle);
        attackHitbox.transform.position += (Vector3)(direction * attackHitbixDistance);

        Instantiate(grannyAttackSFX[Random.Range(0, grannyAttackSFX.Length)], transform.position, Quaternion.Euler(0f, 0f, 90f));

        yield return new WaitForSeconds(0.2f);
        attackHitbox.SetActive(false);

        yield return new WaitForSeconds(attackWaitTime);

        canAttack = true;
        isAttacking = false;
        agent.isStopped = false;
    }
}