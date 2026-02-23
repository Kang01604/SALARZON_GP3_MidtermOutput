using UnityEngine;

public class GameplayFactory : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject explosionPrefab;

    [Header("Pool Sizes")]
    [SerializeField] private int bulletPoolSize    = 20;
    [SerializeField] private int enemyPoolSize     = 10;
    [SerializeField] private int explosionPoolSize = 10;

    private ObjectPool<Bullet>      _bulletPool;
    private ObjectPool<Enemy>       _enemyPool;
    private ObjectPool<ExplosionFX> _explosionPool;
    private Transform _poolRoot;

    private void Awake()
    {
        _poolRoot = new GameObject("PoolRoot").transform;

        Bullet bulletComp = RequireComponent<Bullet>(bulletPrefab, "Bullet");
        if (bulletComp != null)
            _bulletPool = new ObjectPool<Bullet>(bulletComp, bulletPoolSize, _poolRoot);

        Enemy enemyComp = RequireComponent<Enemy>(enemyPrefab, "Enemy");
        if (enemyComp != null)
            _enemyPool = new ObjectPool<Enemy>(enemyComp, enemyPoolSize, _poolRoot);

        ExplosionFX explosionComp = RequireComponent<ExplosionFX>(explosionPrefab, "ExplosionFX");
        if (explosionComp != null)
            _explosionPool = new ObjectPool<ExplosionFX>(explosionComp, explosionPoolSize, _poolRoot);
    }

    public Bullet SpawnBullet(Vector3 position, Quaternion rotation)
    {
        if (_bulletPool == null) return null; 
        Bullet b = _bulletPool.Get(position, rotation);
        if (b == null) return null; 
        b.Init(this);
        return b;
    }

    public Enemy SpawnEnemy(Vector3 position, Quaternion rotation)
    {
        if (_enemyPool == null) return null; 
        Enemy e = _enemyPool.Get(position, rotation);
        if (e == null) return null; 
        e.Init(this);
        return e;
    }

    public ExplosionFX SpawnExplosion(Vector3 position)
    {
        if (_explosionPool == null) return null; 
        ExplosionFX fx = _explosionPool.Get(position, Quaternion.identity);
        if (fx == null) return null; 
        fx.Init(this);
        return fx;
    }

    public void ReleaseBullet   (Bullet b)       => _bulletPool?.Release(b);
    public void ReleaseEnemy    (Enemy e)        => _enemyPool?.Release(e);
    public void ReleaseExplosion(ExplosionFX fx) => _explosionPool?.Release(fx);

    private T RequireComponent<T>(GameObject prefab, string label) where T : Component
    {
        if (prefab == null)
        {
            Debug.LogError($"[GameplayFactory] {label} prefab is not assigned in the Inspector!", this);
            return null;
        }

        T component = prefab.GetComponent<T>();
        if (component == null)
            Debug.LogError($"[GameplayFactory] '{prefab.name}' is missing a {typeof(T).Name} component.", prefab);

        return component;
    }
}