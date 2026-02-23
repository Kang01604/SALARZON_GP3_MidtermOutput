using UnityEngine;
using UnityEngine.SceneManagement;

public interface ICommand
{
    void Execute();
}

public class ShootCommand : ICommand
{
    private readonly GameplayFactory _factory;
    private readonly Transform       _playerTransform;
    private readonly Transform       _firePoint;
    private readonly float           _bulletSpeed;

    public ShootCommand(GameplayFactory factory, Transform playerTransform, Transform firePoint, float bulletSpeed)
    {
        _factory         = factory;
        _playerTransform = playerTransform;
        _firePoint       = firePoint;
        _bulletSpeed     = bulletSpeed;
    }

    public void Execute()
    {
        if (_playerTransform == null || _firePoint == null) return;

        Vector3 fireDir = _playerTransform.forward;
        fireDir.y = 0f;
        if (fireDir.sqrMagnitude < 0.001f) return;
        fireDir.Normalize();

        Bullet bullet = _factory.SpawnBullet(_firePoint.position, Quaternion.LookRotation(fireDir));
        if (bullet == null) return;

        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb == null) return;

        rb.linearVelocity  = fireDir * _bulletSpeed;
        rb.angularVelocity = Vector3.zero;
    }
}

public class PauseCommand : ICommand
{
    private readonly GameController _controller;
    public PauseCommand(GameController controller) => _controller = controller;
    public void Execute() => _controller.TogglePause();
}

public class RestartCommand : ICommand
{
    public void Execute()
    {
        // Unfreeze time before reloading to prevent the new scene from starting paused
        Time.timeScale = 1f;
        
        // This completely wipes out the current scene and restarts it from scratch,
        // which automatically resets Object Pools, timers, and GameState.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}