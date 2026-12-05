// Unity 2022+, C#, Projectile
// Attach ke prefab peluru

using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 50f;
    public float lifetime = 3f;
    public GameObject hitEffect;

    private float damage;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.velocity = transform.forward * speed;
        Destroy(gameObject, lifetime);
    }

    public void Init(float dmg)
    {
        damage = dmg;
    }

    void OnCollisionEnter(Collision col)
    {
        col.gameObject.GetComponent<Health>()?.TakeDamage(damage);
        if (hitEffect != null)
            Instantiate(hitEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
