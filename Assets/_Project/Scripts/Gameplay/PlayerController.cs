using UnityEngine;

namespace VoicePaveRunner
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController I { get; private set; }

        Rigidbody2D rb;
        SpriteRenderer sr;

        public float baseRunSpeed = 4f;
        public Transform groundCheck;
        public float groundCheckRadius = 0.2f;
        public LayerMask groundLayer;
        public float runAnimInterval = 0.15f;

        public bool IsGrounded { get; private set; }
        public bool IsDead { get; private set; }

        float animTimer;
        int animFrame;

        void Awake()
        {
            I = this;
            rb = GetComponent<Rigidbody2D>();
            sr = GetComponent<SpriteRenderer>();
            rb.freezeRotation = true;

            // 防止方形碰撞器尖角卡在道路块接缝处（ghost collision）：
            // 1) 给碰撞器加圆角，让它平滑滑过接缝
            // 2) 使用零摩擦材质，避免接触时被减速
            // 3) 连续碰撞检测 + 插值，运动更平滑
            var col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.sharedMaterial = new PhysicsMaterial2D("PlayerNoFriction")
                {
                    friction = 0f,
                    bounciness = 0f
                };
                if (col is BoxCollider2D box)
                    box.edgeRadius = Mathf.Max(box.edgeRadius, 0.08f);
            }
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        void FixedUpdate()
        {
            if (IsDead) return;

            // 玩家横向速度与相机滚动速度保持一致
            float speed = baseRunSpeed;
            var cam = App.I?.CameraController;
            if (cam != null)
                speed = cam.scrollSpeed;

            rb.velocity = new Vector2(speed, rb.velocity.y);

            if (groundCheck != null)
                IsGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer) != null;
        }

        void OnCollisionStay2D(Collision2D col)
        {
            // 简单的安全网: 玩家站在任何标 Ground 的物体上, 保持最低速度
            if (col.collider.CompareTag("Ground") || col.gameObject.layer == LayerMask.NameToLayer("Ground"))
            {
                if (rb.velocity.y < 0f) rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, -0.1f));
            }
        }

        void Update()
        {
            if (IsDead) return;
            AnimateRun();
        }

        void AnimateRun()
        {
            if (sr == null) return;
            animTimer -= Time.deltaTime;
            if (animTimer <= 0f)
            {
                animTimer = runAnimInterval;
                animFrame = (animFrame + 1) % 3;
                sr.sprite = animFrame switch
                {
                    0 => App.I?.Assets?.playerRun1,
                    1 => App.I?.Assets?.playerRun2,
                    _ => App.I?.Assets?.playerRun3,
                };
            }
        }

        public void Jump(float force)
        {
            if (IsDead) return;
            rb.velocity = new Vector2(rb.velocity.x, 0f);
            rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);
        }

        public void Bounce(float force)
        {
            if (IsDead) return;
            rb.velocity = new Vector2(rb.velocity.x, 0f);
            rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);
        }

        public void Die()
        {
            if (IsDead) return;
            IsDead = true;
            rb.velocity = Vector2.zero;
            rb.simulated = false;
            App.I?.GameManager?.OnPlayerDeath();
        }

        public void Revive()
        {
            IsDead = false;
            rb.simulated = true;
            rb.velocity = Vector2.zero;
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.collider.CompareTag("Obstacle"))
                Die();
        }

        void OnDrawGizmosSelected()
        {
            if (groundCheck != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
            }
        }
    }
}
