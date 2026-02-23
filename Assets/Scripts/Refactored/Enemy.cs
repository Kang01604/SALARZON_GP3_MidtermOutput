using UnityEngine;

// Pooled enemy. Releases itself back to the factory on death instead of calling Destroy().
// Collisions are tag-based — no layer setup or extra scripts needed.
public class Enemy : MonoBehaviour
{
    [SerializeField] private float baseHp = 3f;
    [SerializeField] private float speed  = 3f;

    private float           _hp;
    private Transform       _player;
    private GameController  _controller;
    private GameplayFactory _factory;

    public void Init(GameplayFactory factory)
    {
        _factory    = factory;
        _hp         = baseHp;
        _controller = GameController.Instance;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) _player = p.transform;
    }

    private void Update()
    {
        if (_controller == null)    return;
        if (!_controller.IsPlaying) return;
        if (_player == null)        return;

        transform.position = Vector3.MoveTowards(transform.position, _player.position, speed * Time.deltaTime);
        transform.LookAt(_player.position);

        if (transform.position.y < -50f) transform.position = Vector3.zero;
    }

    private void OnCollisionEnter(Collision c)
    {
        // 1. Check if we hit the player
        if (c.gameObject.CompareTag("Player"))
        {
            GameController.Instance.GameOver();
            Debug.Log("Player died! Press 'R' to retry.");
            return;
        }

        // 2. Otherwise, only react to bullets
        if (!c.gameObject.CompareTag("Bullet")) return;

        _hp -= 1f;
        if (_hp <= 0f)
        {
            _factory.SpawnExplosion(transform.position);
            Release();
        }
    }

    private void Release() => _factory.ReleaseEnemy(this);
}