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
    [SerializeField] public float detectionRange = 5f;
    [SerializeField] private float viewAngle = 90f;
    [SerializeField] private float losePlayertime = 1f;
    [SerializeField] private float agentSpeed = 1.5f;
    [SerializeField] private float losePlayerDistance = 8f;
    [SerializeField] private float attackRange = 2.5f;
    [SerializeField] private float attackCooldown = 3f;
    [SerializeField] private float damage = 1f;
    [SerializeField] private float maxHealth = 5f;
    [SerializeField] private GameObject foodPrefab;
    [SerializeField] private float foodGrowAmount = 0.3f;
    [SerializeField] private float deathDelay = 1.5f;
    [SerializeField] private GameObject deathParticlesPrefab;
    [SerializeField] private float alertDuration = 5f;

    [Header("Sound Effects")]
    public SoundTrigger soundTrigger;
    public SoundTrigger walkingSoundTrigger;
    public SoundTrigger deathSoundtrigger;
    public AudioClip walkingSound;
    public AudioClip attack;
    public AudioClip death;
    public AudioClip damaged;


    private float currentHealth;
    private bool attackCooldownOver;
    private NavMeshAgent _agent;
    private Animator _animator;
    private EnemyState _state = EnemyState.Patrolling;
    private int _currentPatrolIndex;
    private bool _isWaiting;
    private float _timeSinceLostPlayer;
    private bool _isAttacking;
    private bool _isDead;
    private float _stunUntil;
    private bool _wasStunned;
    private float _alertUntil;
    public System.Action onDeath;
    public bool ignoreDetectionRange;

    public void SetPlayer(Transform p)
    {
        Debug.Log($"{name} player set to {(p ? p.name : "NULL")} at {(p ? p.position.ToString() : "-")}");
        player = p;
    }

    private void Start()
    {
        if (!ignoreDetectionRange)
        {
            GoToNextPatrolPoint();
        }
        else
        {
            FollowPlayer();
        }

        _agent.speed = agentSpeed;
        attackCooldownOver = true;

    }
    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
        currentHealth = maxHealth;

    }

    private void Update()
    {
        if (_isDead) return;
        if (Time.time < _stunUntil) { _wasStunned = true; return; }
        if (_wasStunned) { _wasStunned = false; _agent.isStopped = false; }
        bool aware = Time.time < _alertUntil;

        if (ignoreDetectionRange && _state == EnemyState.Patrolling) _state = EnemyState.Following;

        var distanceToPlayer = Vector3.Distance(player.position, transform.position);
        switch (_state)
        {
            case EnemyState.Patrolling:
                Patrol();
                if (distanceToPlayer <= detectionRange && CanSeePlayer())
                {
                    _state = EnemyState.Following;
                }
                break;

            case EnemyState.Following:
                if (_isDead) return;

                FollowPlayer();

                if (distanceToPlayer <= attackRange) _state = EnemyState.Attacking;

                if (!ignoreDetectionRange && (!aware && (!CanSeePlayer()) || distanceToPlayer >= losePlayerDistance))
                {
                    _timeSinceLostPlayer += Time.deltaTime;
                    if (_timeSinceLostPlayer >= losePlayertime)
                    {
                        _state = EnemyState.Patrolling;
                        GoToClosestPatrolPoint();
                        //Debug.Log("Lost player...");
                    }
                }
                else _timeSinceLostPlayer = 0f;

                break;

            case EnemyState.Attacking:
                if (_isDead) return;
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
        UpdateWalkSound();
    }

    void UpdateWalkSound()
    {
        bool walking = !_isDead && _agent.enabled && _agent.isOnNavMesh && _agent.velocity.sqrMagnitude > 0.1f;
        if (walking) walkingSoundTrigger.PlayLoop(walkingSound, volume: 0.1f);
        else if (walkingSoundTrigger.IsPlaying) walkingSoundTrigger.StopSound();
    }
    public void Stun(float duration)
    {
        if (_isDead) return;

        _stunUntil = Time.time + duration;
        _isAttacking = false;
        _state = EnemyState.Following;
        _agent.isStopped = true;

        _animator.Play("Hit");
        UpdateAnimations();
        _animator.ResetTrigger("Attack");
    }

    public void Alert()
    {
        if (_isDead) return;
        _alertUntil = Time.time + alertDuration;

        if (_state == EnemyState.Patrolling)
        {
            _state = EnemyState.Following;
            _isWaiting = false;
            StopCoroutine(nameof(WaitAtPatrolPoint));
            _agent.isStopped = false;
        }
        _timeSinceLostPlayer = 0f;
    }

    public void TakeDamage(float amount)
    {
        //Debug.Log("Worm take damage");
        currentHealth -= amount;
        _animator.SetTrigger("Damage");
        soundTrigger.PlaySound(damaged, volume: 0.5f);

        if (currentHealth <= 0f)
        {
            Death();
            return;
        }

        Alert(); // worm follows player after being damaged
    }

    public void Death()
    {
        _isDead = true;
        walkingSoundTrigger.StopSound();
        // stop worm behavior
        StopAllCoroutines();

        onDeath?.Invoke();

        if (deathParticlesPrefab != null)
        {
            Debug.Log("particles!");
            Instantiate(deathParticlesPrefab, transform.position + Vector3.up * 0.3f, Quaternion.identity);
        }

        _isAttacking = false;
        _agent.isStopped = true;
        _agent.enabled = false;

        // Stop it from blocking or hurting the pig
        foreach (var col in GetComponentsInChildren<Collider>())
            col.enabled = false;

        _animator.SetBool("IsWalking", false);
        _animator.SetTrigger("Die");

        // drop food and remove after the animation
        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        yield return new WaitForSeconds(0.5f);
        deathSoundtrigger.PlaySound(death, volume: 0.2f);
        yield return new WaitForSeconds(deathDelay - 0.5f);

        if (foodPrefab != null)
        {
            var food = Instantiate(foodPrefab, transform.position + Vector3.up * 0.2f, Quaternion.identity);
            if (food.TryGetComponent<FoodItem>(out var item))
                item.growAmount = foodGrowAmount;
        }

        Destroy(gameObject);
    }

    public void DealDamage() // used in animation clip
    {
        if (_isDead) return;
        if (Vector3.Distance(player.position, transform.position) > attackRange * 1.2f) return;

        var health = player.GetComponentInParent<PigHealth>();
        if (health != null) health.TakeDamage(damage);

        Debug.Log("Worm bite!");
    }

    private void OnAnimationEnd() // used in animation clip
    {
        if (_isDead) return;
        _isAttacking = false;
        _state = EnemyState.Following;
        _agent.isStopped = false;

        Debug.Log("Stopped Attacking " + _isAttacking);
    }

    private void Attack()
    {
        _agent.isStopped = true;
        if (_isAttacking) return; // commit to direction of attack instead of changing it

        var direction = (player.position - transform.position).normalized;
        direction.y = 0f;
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    public void PlayAttackSound()
    {
        soundTrigger.PlaySound(attack, volume: 0.5f);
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
        if (_isDead) return;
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
        if (patrolPoints.Length == 0 || _isDead) return;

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
        if (patrolPoints.Length == 0 || _isDead) return;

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
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        Vector3 target = player.position + Vector3.up * 0.5f;
        Vector3 dir = target - origin;

        if (Physics.Raycast(origin, dir.normalized, out RaycastHit hit, dir.magnitude, ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.transform == player || hit.transform.IsChildOf(player);
        }
        return true;
    }
}
