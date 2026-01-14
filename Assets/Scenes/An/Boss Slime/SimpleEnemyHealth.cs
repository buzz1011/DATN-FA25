using System;
using System.Collections;
using UnityEngine;

public class SimpleEnemyHealth : MonoBehaviour, IHittable
{
    [Header("HP")]
    public int maxHP = 30;
    public int currentHP;

    [Header("Anim/Refs")]
    public Animator animator;                 // Animator slime
    public MiniSlimeAttackRelay attackRelay;  // để tắt gai khi chết
    public Collider2D[] collidersToDisable;   // body + spikes
    public Rigidbody2D rb;                    // (tuỳ chọn) recoil khi dính đòn

    [Header("On-Hit Feedback")]
    public bool doHitStop = true;
    public float hitStopDuration = 0.06f;
    public bool doCamShake = true;
    public float shakeDuration = 0.12f;
    public float shakeMagnitude = 0.15f;
    public bool doFlash = true;
    public SpriteRenderer[] flashRenderers;
    public Color flashColor = new Color(1f, 0.4f, 0.4f, 1f);
    public float flashTime = 0.08f;
    public GameObject damagePopupPrefab;

    [Header("Hit Protection")]
    public float hitRecoil = 0f;          // >0 để lùi nhẹ khi dính đòn
    public float hitIFrameSeconds = 0.08f;// né spam nhiều hit cùng khung
    float _lastHitTime = -999f;

    [Header("Death")]
    public bool destroyOnDie = true;
    public float dieRemoveDelay = 2f;

    public event Action OnDied;

    void Awake()
    {
        currentHP = Mathf.Max(1, maxHP);
        if (!rb) rb = GetComponent<Rigidbody2D>();
    }

    public void Hit(HitData data)
    {
        if (currentHP <= 0) return;

        // I-Frame ngắn chống ăn nhiều hit 1 lúc
        if (Time.time - _lastHitTime < hitIFrameSeconds) return;
        _lastHitTime = Time.time;

        int dmg = Mathf.Max(1, data.damage);
        currentHP = Mathf.Max(0, currentHP - dmg);

        // Feedback: hitstop + shake + flash + popup
        if (doHitStop) HitStop2D.I?.Stop(hitStopDuration);
        if (doCamShake) CameraShake2D.Shake(shakeDuration, shakeMagnitude);
        if (doFlash && flashRenderers != null && flashRenderers.Length > 0)
            StartCoroutine(CoFlash());
        if (damagePopupPrefab)
        {
            var go = Instantiate(damagePopupPrefab, (Vector2)transform.position + Vector2.up * 0.6f, Quaternion.identity);
            var pop = go.GetComponent<DamagePopup>();
            if (pop) pop.Show(dmg);
        }

        // Recoil theo hướng từ attacker tới mình
        if (hitRecoil > 0f && rb)
        {
            Vector2 fromAttacker = (Vector2)(transform.position - (Vector3)data.point);
            if (fromAttacker.sqrMagnitude < 0.0001f) fromAttacker = Vector2.right;
            rb.AddForce(fromAttacker.normalized * hitRecoil, ForceMode2D.Impulse);
        }

        if (currentHP <= 0)
        {
            animator?.SetTrigger("DieTrig");
            attackRelay?.AttackOff();
            foreach (var c in collidersToDisable) if (c) c.enabled = false;
            OnDied?.Invoke();
            if (destroyOnDie) Destroy(gameObject, dieRemoveDelay);
        }
        else
        {
            animator?.SetTrigger("DamageTrig");
        }
    }

    IEnumerator CoFlash()
    {
        var originals = new Color[flashRenderers.Length];
        for (int i = 0; i < flashRenderers.Length; i++)
        {
            if (!flashRenderers[i]) continue;
            originals[i] = flashRenderers[i].color;
            flashRenderers[i].color = flashColor;
        }
        yield return new WaitForSeconds(flashTime);
        for (int i = 0; i < flashRenderers.Length; i++)
        {
            if (!flashRenderers[i]) continue;
            flashRenderers[i].color = originals[i];
        }
    }
}
