using UnityEngine;

public class IceBlock : MonoBehaviour
{
    [Header("Cấu hình băng")]
    public int maxHP = 5;
    public float minHitVelocity = 1.8f;
    public float hitCooldown = 0.3f;

    [Header("Visual")]
    public Color fullColor = new Color(0.5f, 0.8f, 1.0f, 0.9f);
    public Color crackedColor = new Color(0.5f, 0.8f, 1.0f, 0.5f);

    private int hp;
    private SpriteRenderer sr;
    private float lastHitTime;

    public AudioSource crackSound;

    void Start()
    {
        hp = maxHP;
        sr = GetComponent<SpriteRenderer>();
        sr.color = fullColor;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (!col.collider.CompareTag("Ball")) return;

        float impactForce = col.relativeVelocity.magnitude;

        // Hit yếu → bỏ qua
        if (impactForce < minHitVelocity) return;

        // Gọi hit (cooldown xử lý bên trong)
        TakeHit();
    }

    public void TakeHit()
    {
        // Cooldown thực sự
        if (Time.time - lastHitTime < hitCooldown) return;
        lastHitTime = Time.time;

        PlayCrack();
        hp--;

        if (hp == 1)
        {
            sr.color = crackedColor;
        }
        else if (hp <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void PlayCrack()
    {
        if (crackSound != null)
            crackSound.Play();
    }
}