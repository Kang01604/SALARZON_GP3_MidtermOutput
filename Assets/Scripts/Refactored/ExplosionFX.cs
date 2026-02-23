using UnityEngine;

// Pooled explosion effect. Releases itself back to the factory when its duration elapses.
public class ExplosionFX : MonoBehaviour
{
    [SerializeField] private float duration = 1f;

    private float           _timer;
    private GameplayFactory _factory;

    /// <summary>Called by the factory each time this object is retrieved from the pool.</summary>
    public void Init(GameplayFactory factory)
    {
        _factory = factory;
    }

    private void OnEnable()
    {
        // Reset timer every reuse
        _timer = 0f;
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= duration) Release();
    }

    private void Release()
    {
        _factory.ReleaseExplosion(this);
    }
}
