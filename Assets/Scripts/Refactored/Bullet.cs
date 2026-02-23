using UnityEngine;

// Pooled bullet. Releases itself back to the factory instead of calling Destroy().
// Collisions are tag-based — no layer setup or extra scripts needed.
[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float life = 2.5f;

    private float           _timer;
    private Rigidbody       _rb;
    private GameplayFactory _factory;

    private void Awake() => _rb = GetComponent<Rigidbody>();

    public void Init(GameplayFactory factory)
    {
        _factory = factory;
    }

    private void OnEnable()
    {
        _timer = 0f;
        if (_rb != null)
        {
            _rb.linearVelocity  = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
        }
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= life) Release();
    }

    private void OnCollisionEnter(Collision c)
    {
        // Only react to enemies — ignore everything else (walls, floor, etc.)
        if (!c.gameObject.CompareTag("Enemy")) return;

        _factory.SpawnExplosion(transform.position);
        Release();
    }

    private void Release() => _factory.ReleaseBullet(this);
}