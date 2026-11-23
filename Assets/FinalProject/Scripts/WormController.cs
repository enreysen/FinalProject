// Source:  Simple Enemy AI in Unity (Patrol, Chase, Attack) by PitilT (https://www.youtube.com/watch?v=l8ADGZTwhmk)

using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
    Patrolling,
    Following,
    Attacking
}

public class WormController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] patrolPoints;

    [Header("Worm Settings")]
    [SerializeField] private float patrolWaitTime = 2f;
    [SerializeField] private float stopAtDistance = 0.5f;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float viewAngle = 90f;
    [SerializeField] private float losePlayertime = 1f;
    [SerializeField] private float agentSpeed = 1.5f;
    [SerializeField] private float losePlayerDistance = 8f;
    [SerializeField] private float attackRange = 2.5f;
    [SerializeField] private float attackCooldown = 3f;
    [SerializeField] private float damage = 1f;
    private bool attackCooldownOver;
    private NavMeshAgent _agent;
    private Animator _animator;
    private EnemyState _state = EnemyState.Patrolling;
    private int _currentPatrolIndex;
    private bool _isWaiting;
    private float _timeSinceLostPlayer;
    private bool _isAttacking;

    private void Start()
    {
        GoToNextPatrolPoint();
        _agent.speed = agentSpeed;

        attackCooldownOver = true;

    }
    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        var distanceToPlayer = Vector3.Distance(player.position, transform.position);
        switch (_state)
        {
            case EnemyState.Patrolling:
                Patrol();
                if (distanceToPlayer <= detectionRange && CanSeePlayer())
                {
                    _state = EnemyState.Following;
                }
                //Debug.Log("Patrolling...");
                break;

            case EnemyState.Following:
                FollowPlayer();
                if (distanceToPlayer <= attackRange)
                {
                    _state = EnemyState.Attacking;
                }
                if (!CanSeePlayer() || distanceToPlayer >= losePlayerDistance)
                {
                    _timeSinceLostPlayer += Time.deltaTime;
                    if (_timeSinceLostPlayer >= losePlayertime)
                    {
                        _state = EnemyState.Patrolling;
                        GoToClosestPatrolPoint();
                        //Debug.Log("Lost player...");
                    }
                }
                else
                {
                    _timeSinceLostPlayer = 0f;
                    //Debug.Log("Following player!");

                }
                break;

            case EnemyState.Attacking:
                if (IsFacingPlayer()) Attack();

                if (!_isAttacking && attackCooldownOver && distanceToPlayer <= attackRange)
                {
                    StartAttack();
                }

                if (!_isAttacking && distanceToPlayer > attackRange)
                {
                    _state = EnemyState.Following;
                    _agent.isStopped = false;
                }
                //Debug.Log(_isAttacking);

                break;
        }

        UpdateAnimations();
    }

    public void DealDamage() // used in animation clip
    {
        if (Vector3.Distance(player.position, transform.position) > attackRange * 1.2f) return;

        var health = player.GetComponentInParent<PigHealth>();
        if (health != null) health.TakeDamage(damage);

        Debug.Log("Worm bite!");
    }

    private void OnAnimationEnd() // used in animation clip
    {
        _isAttacking = false;
        _state = EnemyState.Following;
        _agent.isStopped = false;

        //Debug.Log("Stopped Attacking");
    }
    private void Attack()
    {
        _agent.isStopped = true;
        var direction = (player.position - transform.position).normalized;
        direction.y = 0f;
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void StartAttack()
    {
        if (!attackCooldownOver) return;
        StartCoroutine(AttackCooldownRoutine());

        _agent.isStopped = true;
        _isAttacking = true;
        _animator.SetTrigger("Attack");
    }

    private IEnumerator AttackCooldownRoutine()
    {
        attackCooldownOver = false;
        yield return new WaitForSeconds(attackCooldown);
        attackCooldownOver = true;
    }

    private void FollowPlayer()
    {
        _agent.speed = agentSpeed * 2;
        _agent.SetDestination(player.position);
    }

    private void Patrol()
    {
        if (_isWaiting) return;
        _agent.speed = agentSpeed;
        if (!_agent.pathPending && _agent.remainingDistance <= stopAtDistance)
        {
            StartCoroutine(WaitAtPatrolPoint());
        }
    }

    private void GoToClosestPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;

        var closestIndex = 0;
        var closestDistance = float.MaxValue;

        for (var i = 0; i < patrolPoints.Length; i++)
        {
            var distance = Vector3.Distance(transform.position, patrolPoints[i].position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        _currentPatrolIndex = closestIndex;
        _agent.SetDestination(patrolPoints[_currentPatrolIndex].position);
    }

    private IEnumerator WaitAtPatrolPoint()
    {
        _isWaiting = true;
        _agent.isStopped = true;
        yield return new WaitForSeconds(patrolWaitTime);

        _agent.isStopped = false;
        GoToNextPatrolPoint();
        _isWaiting = false;
    }

    private void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;

        _agent.SetDestination(patrolPoints[_currentPatrolIndex].position);
        _currentPatrolIndex = (_currentPatrolIndex + 1) % patrolPoints.Length;
    }

    private void UpdateAnimations()
    {
        var isWalking = _agent.velocity.sqrMagnitude > 0.01f;
        _animator.SetBool("IsWalking", isWalking);
    }

    private bool CanSeePlayer()
    {
        //if (IsFacingPlayer() && HasClearPathToPlayer()) Debug.Log("can see player");
        return (IsFacingPlayer() || IsNearPlayer()) && HasClearPathToPlayer();

    }

    private bool IsNearPlayer()
    {
        var distance = Vector3.Distance(transform.position, player.position);
        if (distance <= detectionRange) return true;

        return false;
    }
    private bool IsFacingPlayer()
    {
        var dirToPlayer = (player.position - transform.position).normalized;
        var angle = Vector3.Angle(transform.forward, dirToPlayer);
        return angle <= viewAngle / 2f;
    }

    private bool HasClearPathToPlayer()
    {
        var dirToPlayer = player.position - transform.position;
        if (Physics.Raycast(transform.position, dirToPlayer.normalized, out RaycastHit hit, dirToPlayer.magnitude))
        {
            return hit.transform == player;
        }

        return true;
    }
}
