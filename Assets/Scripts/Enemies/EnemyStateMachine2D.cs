using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class EnemyStateMachine2D : MonoBehaviour
{
    public enum EnemyState
    {
        Patrol,
        Chase,
        Hurt
    }

    [Header("Patrol")]
    [SerializeField] private float patrolSpeed = 2.2f;
    [SerializeField] private float patrolHalfDistance = 3.0f;

    [Header("Chase")]
    [SerializeField] private float chaseSpeed = 4.0f;
    [SerializeField] private float detectionRange = 6.0f;
    [SerializeField] private Transform playerTarget;

    [Header("Hurt Feedback")]
    [SerializeField] private float hurtDuration = 0.2f;
    [SerializeField] private Color normalColor = new Color(0.25f, 0.85f, 0.45f, 1f);
    [SerializeField] private Color hurtColor = new Color(1f, 0.35f, 0.35f, 1f);

    public EnemyState CurrentState { get; private set; } = EnemyState.Patrol;

    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;
    private float _startX;
    private int _patrolDirection = 1;
    private Coroutine _hurtRoutine;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.freezeRotation = true;

        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteRenderer.color = normalColor;

        _startX = transform.position.x;

        if (playerTarget == null)
        {
            GameObject foundPlayer = GameObject.FindGameObjectWithTag("Player");
            if (foundPlayer != null)
            {
                playerTarget = foundPlayer.transform;
            }
        }
    }

    private void Update()
    {
        if (CurrentState == EnemyState.Hurt)
        {
            return;
        }

        if (playerTarget != null && playerTarget.gameObject.activeInHierarchy)
        {
            float distanceToPlayer = Mathf.Abs(playerTarget.position.x - transform.position.x);
            CurrentState = distanceToPlayer <= detectionRange ? EnemyState.Chase : EnemyState.Patrol;
        }
        else
        {
            CurrentState = EnemyState.Patrol;
        }
    }

    private void FixedUpdate()
    {
        if (CurrentState == EnemyState.Hurt)
        {
            _rb.linearVelocity = new Vector2(0f, _rb.linearVelocity.y);
            return;
        }

        if (CurrentState == EnemyState.Chase && playerTarget != null)
        {
            float deltaX = playerTarget.position.x - transform.position.x;
            float moveDir = Mathf.Abs(deltaX) > 0.15f ? Mathf.Sign(deltaX) : 0f;
            _rb.linearVelocity = new Vector2(moveDir * chaseSpeed, _rb.linearVelocity.y);
            return;
        }

        float nextX = transform.position.x + _patrolDirection * patrolSpeed * Time.fixedDeltaTime;
        if (nextX > _startX + patrolHalfDistance)
        {
            nextX = _startX + patrolHalfDistance;
            _patrolDirection = -1;
        }
        else if (nextX < _startX - patrolHalfDistance)
        {
            nextX = _startX - patrolHalfDistance;
            _patrolDirection = 1;
        }

        _rb.linearVelocity = new Vector2(_patrolDirection * patrolSpeed, _rb.linearVelocity.y);
    }

    public void TriggerHurt()
    {
        if (_hurtRoutine != null)
        {
            StopCoroutine(_hurtRoutine);
        }

        _hurtRoutine = StartCoroutine(HurtRoutine());
    }

    private IEnumerator HurtRoutine()
    {
        CurrentState = EnemyState.Hurt;
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = hurtColor;
        }

        yield return new WaitForSeconds(Mathf.Max(0.05f, hurtDuration));

        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = normalColor;
        }

        _hurtRoutine = null;
        CurrentState = EnemyState.Patrol;
    }

    private void OnDrawGizmosSelected()
    {
        float centerX = Application.isPlaying ? _startX : transform.position.x;
        Vector3 leftPoint = new Vector3(centerX - patrolHalfDistance, transform.position.y, transform.position.z);
        Vector3 rightPoint = new Vector3(centerX + patrolHalfDistance, transform.position.y, transform.position.z);

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(leftPoint, rightPoint);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}