// using UnityEngine;

// public class BeeFlyState : EnemyState
// {
//     private static readonly int HashFly = Animator.StringToHash("Beefly");

//     private float detectRange;
//     private float attackRange;
//     private float chaseSpeed;

//     // Tuning (có thể chỉnh nếu muốn mượt hơn)
//     private const float slowDownRadiusFactor = 0.75f; // bán kính giảm tốc = 75% vòng đỏ
//     private const float minSpeedNearTarget   = 0.25f; // tốc độ tối thiểu khi sát vòng đỏ
//     private const float accelTime            = 0.30f; // thời gian để đạt tới targetSpeed (gia tốc mượt)
//     private const float attackEnterHold      = 0.12f; // cần ở trong vòng đỏ liên tục bấy nhiêu giây mới vào Angry
//     private const float attackEnterBuffer    = 0.05f; // vào đỏ “sâu” hơn chút để tránh nháy

//     private float slowDownRadius;
//     private float currentSpeed;
//     private float timeInRed;
//     private float enterTime;

//     public BeeFlyState(EnemyController enemy, StateMachine sm) : base(enemy, sm) { }

//     public override void Enter()
//     {
//         if (enemy.attackManager != null)
//         {
//             detectRange = enemy.attackManager.DetectionRange;
//             attackRange = enemy.attackManager.AttackRange;
//             chaseSpeed  = enemy.attackManager.ApproachSpeed;
//         }
//         else
//         {
//             var a = enemy.attackSO.attack;
//             detectRange = a.detectionRange;
//             attackRange = a.attackRange;
//             chaseSpeed  = a.approachSpeed > 0f ? a.approachSpeed : a.speed;
//         }

//         slowDownRadius = Mathf.Max(0.2f, attackRange * slowDownRadiusFactor);
//         currentSpeed   = 0f;
//         timeInRed      = 0f;
//         enterTime      = Time.time;

//         enemy.animator.Play(HashFly);
//         if (enemy.player) enemy.FaceTo(enemy.player.position);
//     }

//     public override void LogicUpdate()
//     {
//         if (enemy.player == null)
//         {
//             stateMachine.ChangeState(new BeeIdleState(enemy, stateMachine));
//             return;
//         }

//         Vector2 pos    = enemy.transform.position;
//         Vector2 target = enemy.player.position;
//         float dist     = Vector2.Distance(pos, target);

//         enemy.FaceTo(target);

//         // Rời khỏi vòng vàng → Idle
//         if (dist > detectRange)
//         {
//             stateMachine.ChangeState(new BeeIdleState(enemy, stateMachine));
//             return;
//         }

//         // Tính tốc độ mục tiêu theo “arrive”: càng gần vòng đỏ càng chậm
//         float targetSpeed;
//         if (dist <= attackRange + slowDownRadius)
//         {
//             // t = 0 khi ở sát vòng đỏ, t = 1 khi ở rìa ngoài của vùng giảm tốc
//             float t = Mathf.InverseLerp(attackRange + 0.001f, attackRange + slowDownRadius, Mathf.Max(dist, attackRange + 0.001f));
//             targetSpeed = Mathf.Lerp(minSpeedNearTarget, chaseSpeed, t);
//         }
//         else
//         {
//             targetSpeed = chaseSpeed;
//         }

//         // Gia tốc mượt tới targetSpeed
//         float accel = chaseSpeed / Mathf.Max(0.05f, accelTime);
//         currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, accel * Time.deltaTime);

//         // Di chuyển
//         enemy.MoveTowards(target, currentSpeed);

//         // Điều kiện vào Angry (chống nháy):
//         // - Ở trong vòng đỏ "sâu" hơn một chút (attackRange - buffer)
//         // - Giữ liên tục >= attackEnterHold
//         // - Qua thời điểm cooldown
//         if (dist <= (attackRange - attackEnterBuffer))
//         {
//             timeInRed += Time.deltaTime;
//             if (timeInRed >= attackEnterHold && Time.time >= enemy.nextAttackAllowedTime)
//             {
//                 stateMachine.ChangeState(new BeeAngryState(enemy, stateMachine));
//                 return;
//             }
//         }
//         else
//         {
//             timeInRed = 0f;
//         }
//     }
// }
