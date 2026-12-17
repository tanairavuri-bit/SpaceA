using UnityEngine;

[DefaultExecutionOrder(100)]
public class Projectile : MonoBehaviour
{
    public Vector3 direction = Vector3.forward;
    public float speed = 90f;
    public float life = 2.2f;
    public int damage = 1;
    public float collisionRadius = 0.22f;

    float age;
    bool hasHit;

    void Update()
    {
        if (hasHit) return;

        Vector3 start = transform.position;
        Vector3 end = start + direction.normalized * speed * Time.deltaTime;

        // Swept relative-motion test: checks the full projectile path against each
        // asteroid's movement path, so fast bolts cannot tunnel through targets.
        Asteroid[] asteroids = FindObjectsOfType<Asteroid>();
        foreach (Asteroid asteroid in asteroids)
        {
            if (asteroid == null) continue;

            Vector3 relativeStart = start - asteroid.PreviousPosition;
            Vector3 relativeEnd = end - asteroid.transform.position;
            Vector3 relativeDelta = relativeEnd - relativeStart;
            float denominator = relativeDelta.sqrMagnitude;
            float t = denominator > 0.000001f
                ? Mathf.Clamp01(-Vector3.Dot(relativeStart, relativeDelta) / denominator)
                : 0f;
            Vector3 closest = relativeStart + relativeDelta * t;
            float hitDistance = collisionRadius + asteroid.HitRadius;

            if (closest.sqrMagnitude <= hitDistance * hitDistance)
            {
                hasHit = true;
                asteroid.Hit(damage);
                Destroy(gameObject);
                return;
            }
        }

        transform.position = end;
        age += Time.deltaTime;
        if (age >= life) Destroy(gameObject);
    }
}
