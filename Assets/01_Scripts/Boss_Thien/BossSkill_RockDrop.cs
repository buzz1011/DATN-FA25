using UnityEngine;
using System.Collections;

public class BossSkill_RockDrop : MonoBehaviour
{
    [Header("Refs")]
    public Animator anim;
    public Transform player;
    public EnemyHealth enemyHealth;

    [Header("Rock Settings")]
    public GameObject fallingRockPrefab;
    public float rockHeightOffset = 6f;
    public float spreadX = 2f; // lệch trái phải khi spawn

    [Header("Skill Flow")]
    public int dropsPerSkill = 5;   // số lần thả đá cho 1 skill
    public float delayBetweenDrops = 1f;
    public float cooldown = 2f;     // cooldown trước khi skill khác

    private bool isCasting = false;
    private int dropsLeft = 0;

    public bool CanCast => !isCasting && enemyHealth.currentHearts > 0;

    public System.Action OnSkillFinished; // cho AI biết chuyển skill

    void Start()
    {
        StartRockDrop(); // test ngay khi vào game
    }

    public void StartRockDrop()
    {
        if (!CanCast) return;
        StartCoroutine(RockDropRoutine());
    }

    IEnumerator RockDropRoutine()
    {
        isCasting = true;
        dropsLeft = dropsPerSkill;

        while (dropsLeft > 0 && enemyHealth.currentHearts > 0)
        {
            anim.SetTrigger("RockDrop");  // animation giơ tay

            // CHỜ Animation Event gọi AE_SpawnRock() → thả 1 đá
            yield return new WaitUntil(() => _spawnedThisRound);
            _spawnedThisRound = false;

            yield return new WaitForSeconds(delayBetweenDrops);
            dropsLeft--;
        }

        yield return new WaitForSeconds(cooldown);

        isCasting = false;
        OnSkillFinished?.Invoke(); // báo AI chuyển skill
    }

    // ===========================================================
    // Animation Event gọi hàm này đúng khung
    // ===========================================================
    private bool _spawnedThisRound = false;

    public void AE_SpawnRock()
    {
        if (player == null || fallingRockPrefab == null) return;

        float offsetX = Random.Range(-spreadX, spreadX);
        Vector3 spawnPos = player.position + new Vector3(offsetX, rockHeightOffset, 0);
        Instantiate(fallingRockPrefab, spawnPos, Quaternion.identity);

        _spawnedThisRound = true;
    }
}
