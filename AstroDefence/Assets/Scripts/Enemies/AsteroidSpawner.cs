using UnityEngine;

[DefaultExecutionOrder(-200)]
public class AsteroidSpawner : MonoBehaviour
{
    public float interval = 2.0f;
    public int wave = 1;
    public float minimumSpawnDistance = 48f;
    public float maximumSpawnDistance = 62f;

    float timer;
    public System.Action<Asteroid> Spawned;

    public void SetWave(int value)
    {
        wave = value;
        interval = Mathf.Max(0.65f, 2.0f - (wave - 1) * 0.12f);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            Spawn();
        }
    }

    void Spawn()
    {
        Camera cam = Camera.main;
        if (cam == null || KeyboardSpatialMapper.Keys.Count == 0) return;

        int roll = Random.Range(0, 100);
        int hp = roll < 55 ? 1 : roll < 88 ? 2 : 3;
        int score = hp == 1 ? 10 : hp == 2 ? 25 : 50;
        int damage = hp == 1 ? 5 : hp == 2 ? 10 : 20;
        float size = hp == 1 ? 0.72f : hp == 2 ? 1.05f : 1.45f;
        float speed = (hp == 1 ? 8.5f : hp == 2 ? 7.2f : 6.2f) + (wave - 1) * 0.35f;

        // Pick a physical keyboard key and spawn the asteroid on that exact camera ray.
        var key = KeyboardSpatialMapper.Keys[Random.Range(0, KeyboardSpatialMapper.Keys.Count)];
        Ray laneRay = cam.ViewportPointToRay(new Vector3(key.uv.x, key.uv.y, 0f));
        Vector3 towardCamera = -laneRay.direction;
        float distance = Random.Range(minimumSpawnDistance, maximumSpawnDistance);
        Vector3 spawnPosition = laneRay.GetPoint(distance);

        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = hp == 1 ? "Small Asteroid" : hp == 2 ? "Medium Asteroid" : "Armoured Asteroid";
        go.transform.position = spawnPosition;
        go.transform.localScale = Vector3.one * size;

        var collider = go.GetComponent<SphereCollider>();
        collider.isTrigger = true;
        var body = go.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;

        var asteroid = go.AddComponent<Asteroid>();
        Color tint = hp == 1 ? new Color(0.55f, 0.78f, 0.95f) :
                     hp == 2 ? new Color(0.95f, 0.68f, 0.35f) :
                               new Color(0.95f, 0.35f, 0.28f);
        asteroid.Configure(hp, score, damage, speed, tint, towardCamera, key.code, key.label);
        asteroid.OnDestroyed = OnAsteroidDestroyed;
        Spawned?.Invoke(asteroid);
    }

    void OnAsteroidDestroyed(Asteroid asteroid)
    {
        if (GameManager.Instance != null)
            GameManager.Instance.AsteroidKilled(asteroid.points);
    }
}
