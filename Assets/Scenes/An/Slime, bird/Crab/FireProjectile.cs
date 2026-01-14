// using UnityEngine;

// /// <summary>
// /// Đạn lửa đơn giản:
// /// - Bay thẳng theo 1 hướng được truyền vào.
// /// - Sau lifeTime giây thì tự Destroy.
// /// - Không xử lý damage, bạn dùng script damage sẵn có trên prefab.
// /// </summary>
// public class FireProjectile : MonoBehaviour
// {
//     [Tooltip("Tốc độ bay của đạn.")]
//     public float speed = 5f;

//     [Tooltip("Thời gian tồn tại trước khi tự hủy.")]
//     public float lifeTime = 2f;

//     // Hướng bay (được set bởi Init)
//     private Vector2 moveDir = Vector2.right;

//     public void Init(Vector2 dir)
//     {
//         if (dir.sqrMagnitude > 0.0001f)
//             moveDir = dir.normalized;
//         else
//             moveDir = Vector2.right;
//     }

//     private void Start()
//     {
//         // Tự hủy sau lifeTime giây
//         Destroy(gameObject, lifeTime);
//     }

//     private void Update()
//     {
//         // Di chuyển đạn mỗi frame
//         transform.position += (Vector3)(moveDir * speed * Time.deltaTime);
//     }
// }
