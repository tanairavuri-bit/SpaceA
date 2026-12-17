using UnityEngine;

public class WeaponController : MonoBehaviour
{
    public Camera playerCamera;
    public float projectileSpeed = 90f;
    public int projectileDamage = 3;
    public float muzzleDistance = 4.2f;
    public System.Action<KeyCode, Vector2> Fired;

    Material boltMaterial;

    void Awake()
    {
        if (playerCamera == null) playerCamera = Camera.main;
        Shader shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        boltMaterial = new Material(shader);
        boltMaterial.color = new Color(0.08f, 0.9f, 1f, 1f);
    }

    void Update()
    {
        if (playerCamera == null) playerCamera = Camera.main;
        if (playerCamera == null || (GameManager.Instance != null &&
            (GameManager.Instance.Paused || GameManager.Instance.GameOver))) return;

        foreach (var key in KeyboardSpatialMapper.Keys)
        {
            if (KeyboardSpatialMapper.Pressed(key.code))
                Fire(key.code, key.uv);
        }
    }

    void Fire(KeyCode key, Vector2 uv)
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(uv.x, uv.y, 0f));
        Vector3 direction = ray.direction.normalized;

        // A bright elongated bolt is deliberately large enough to see in the Game view.
        GameObject bolt = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        bolt.name = "Visible Energy Bolt - " + key;
        bolt.transform.position = ray.GetPoint(muzzleDistance);
        bolt.transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);
        bolt.transform.localScale = new Vector3(0.10f, 0.48f, 0.10f);

        var boltRenderer = bolt.GetComponent<Renderer>();
        boltRenderer.material = boltMaterial;
        var collider = bolt.GetComponent<Collider>();
        if (collider != null) Destroy(collider);

        var trail = bolt.AddComponent<TrailRenderer>();
        trail.time = 0.18f;
        trail.startWidth = 0.13f;
        trail.endWidth = 0.015f;
        trail.material = boltMaterial;
        trail.minVertexDistance = 0.03f;

        var projectile = bolt.AddComponent<Projectile>();
        projectile.direction = direction;
        projectile.speed = projectileSpeed;
        projectile.damage = projectileDamage;
        projectile.collisionRadius = 0.22f;

        Fired?.Invoke(key, uv);
    }

    void OnDestroy()
    {
        if (boltMaterial != null) Destroy(boltMaterial);
    }
}
