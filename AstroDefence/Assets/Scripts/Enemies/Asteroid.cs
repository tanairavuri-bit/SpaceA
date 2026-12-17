using UnityEngine;

[DefaultExecutionOrder(-100)]
public class Asteroid : MonoBehaviour
{
    public int health = 1, points = 10, damage = 5;
    public float speed = 9f;
    public KeyCode laneKey;
    public string laneLabel;
    public Vector3 travelTowardCamera;
    TextMesh keyMarker;
    Camera mainCamera;
    public Vector3 PreviousPosition { get; private set; }
    public float HitRadius => Mathf.Max(transform.lossyScale.x, transform.lossyScale.y, transform.lossyScale.z) * 0.5f;

    public System.Action<Asteroid> OnDestroyed;
    MaterialPropertyBlock block;

    public void Configure(int hp, int score, int hit, float velocity, Color color, Vector3 towardCamera, KeyCode key, string keyText)
    {
        health = hp;
        points = score;
        damage = hit;
        speed = velocity;
        travelTowardCamera = towardCamera.normalized;
        laneKey = key;
        laneLabel = keyText;
        mainCamera = Camera.main;
        CreateKeyMarker();

        var renderer = GetComponent<Renderer>();
        block = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(block);
        block.SetColor("_Color", color);
        renderer.SetPropertyBlock(block);
        PreviousPosition = transform.position;
    }

    void CreateKeyMarker()
    {
        var markerObject = new GameObject("Required Keyboard Key");
        markerObject.transform.SetParent(transform, false);
        markerObject.transform.localPosition = Vector3.up * (HitRadius + 0.28f);
        keyMarker = markerObject.AddComponent<TextMesh>();
        keyMarker.text = laneLabel;
        keyMarker.anchor = TextAnchor.MiddleCenter;
        keyMarker.alignment = TextAlignment.Center;
        keyMarker.characterSize = 0.12f;
        keyMarker.fontSize = 64;
        keyMarker.fontStyle = FontStyle.Bold;
        keyMarker.color = Color.white;
        keyMarker.GetComponent<MeshRenderer>().sortingOrder = 10;
    }

    void Update()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (keyMarker != null && mainCamera != null)
            keyMarker.transform.rotation = Quaternion.LookRotation(mainCamera.transform.position - keyMarker.transform.position);

        PreviousPosition = transform.position;
        transform.position += travelTowardCamera * speed * Time.deltaTime;
        transform.Rotate(new Vector3(23f, 37f, 17f) * Time.deltaTime, Space.Self);

        // Use distance to the camera, not world Z: keyboard lanes are angled rays.
        Camera cam = Camera.main;
        if (cam != null && Vector3.Distance(transform.position, cam.transform.position) <= 3.2f)
        {
            var manager = GameManager.Instance;
            if (manager != null) manager.ReachedShip(this);
            else Destroy(gameObject);
        }
    }

    public void Hit(int amount)
    {
        if (health <= 0) return;
        health -= amount;
        if (health <= 0)
        {
            OnDestroyed?.Invoke(this);
            Destroy(gameObject);
        }
    }
}
