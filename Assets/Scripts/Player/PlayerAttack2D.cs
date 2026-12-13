using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack2D : MonoBehaviour
{
    [Header("Attack Timing")]
    [SerializeField] private int attackDamage = 25;
    [SerializeField] private float attackCooldown = 0.4f;
    [SerializeField] private float activeHitDuration = 0.12f;

    [Header("Hitbox")]
    [SerializeField] private Transform attackOrigin;
    [SerializeField] private Vector2 attackBoxSize = new Vector2(1.1f, 0.8f);
    [SerializeField] private LayerMask targetLayer = ~0;

    [Header("Optional Visual Feedback")]
    [SerializeField] private GameObject attackVisual;

    private float _cooldownTimer;
    private float _facingSign = 1f;
    private float _baseOriginX;
    private bool _isAttacking;
    private Coroutine _attackRoutine;

    private void Awake()
    {
        if (attackOrigin != null)
        {
            _baseOriginX = Mathf.Abs(attackOrigin.localPosition.x);
            if (Mathf.Approximately(_baseOriginX, 0f))
            {
                _baseOriginX = 0.85f;
            }
        }

        if (attackVisual != null)
        {
            attackVisual.SetActive(false);
        }
    }

    private void Update()
    {
        if (_cooldownTimer > 0f)
        {
            _cooldownTimer -= Time.deltaTime;
        }

        UpdateFacingDirection();
        ReadAttackInput();
    }

    private void UpdateFacingDirection()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                _facingSign = -1f;
            }
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                _facingSign = 1f;
            }
        }

        if (attackOrigin != null)
        {
            Vector3 localPos = attackOrigin.localPosition;
            localPos.x = _baseOriginX * _facingSign;
            attackOrigin.localPosition = localPos;
        }

        if (attackVisual != null)
        {
            Vector3 scale = attackVisual.transform.localScale;
            scale.x = Mathf.Abs(scale.x) * _facingSign;
            attackVisual.transform.localScale = scale;
        }
    }

    private void ReadAttackInput()
    {
        if (_cooldownTimer > 0f || _isAttacking)
        {
            return;
        }

        bool attackPressed = false;

        if (Keyboard.current != null &&
            (Keyboard.current.jKey.wasPressedThisFrame || Keyboard.current.zKey.wasPressedThisFrame))
        {
            attackPressed = true;
        }

        if (!attackPressed && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            attackPressed = true;
        }

        if (attackPressed)
        {
            _attackRoutine = StartCoroutine(PerformAttackRoutine());
        }
    }

    public void TryAttack()
    {
        if (_cooldownTimer > 0f || _isAttacking)
        {
            return;
        }

        _attackRoutine = StartCoroutine(PerformAttackRoutine());
    }

    private IEnumerator PerformAttackRoutine()
    {
        _isAttacking = true;
        _cooldownTimer = attackCooldown;

        if (attackVisual != null)
        {
            attackVisual.SetActive(true);
        }

        DetectAndDamageTargets();

        float holdTime = Mathf.Max(0.02f, activeHitDuration);
        yield return new WaitForSeconds(holdTime);

        if (attackVisual != null)
        {
            attackVisual.SetActive(false);
        }

        _isAttacking = false;
        _attackRoutine = null;
    }

    private void DetectAndDamageTargets()
    {
        Vector2 originPos = attackOrigin != null ? (Vector2)attackOrigin.position : (Vector2)transform.position;
        Collider2D[] hits = Physics2D.OverlapBoxAll(originPos, attackBoxSize, 0f, targetLayer);

        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D hit = hits[i];
            if (hit == null || hit.transform == transform || hit.transform.IsChildOf(transform))
            {
                continue;
            }

            IDamageable damageable = hit.GetComponent<IDamageable>();
            if (damageable == null)
            {
                damageable = hit.GetComponentInParent<IDamageable>();
            }

            if (damageable != null)
            {
                damageable.TakeDamage(attackDamage);
                continue;
            }

            SlimeEnemy2D slime = hit.GetComponent<SlimeEnemy2D>();
            if (slime == null)
            {
                slime = hit.GetComponentInParent<SlimeEnemy2D>();
            }

            if (slime != null)
            {
                slime.TakeDamage(attackDamage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 originPos = attackOrigin != null ? (Vector2)attackOrigin.position : (Vector2)transform.position;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(originPos, attackBoxSize);
    }
}