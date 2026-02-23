using UnityEngine;

public interface IGameState
{
    void Enter();
    void Tick();
    void PhysicsTick();
    void Exit();
}

public class PlayingState : IGameState
{
    private readonly GameController  _controller;
    private readonly InputHandler    _input;
    private readonly GameplayFactory _factory;
    private readonly Transform[]     _spawnPoints;
    private readonly float           _spawnInterval;

    private float _spawnTimer;
    private float _fireTimer;

    // Tracks which spawn point we are currently using as a rotational guide
    private int _currentGuideIndex = 0;

    public PlayingState(
        GameController  controller,
        InputHandler    input,
        GameplayFactory factory,
        Transform[]     spawnPoints,
        float           spawnInterval)
    {
        _controller    = controller;
        _input         = input;
        _factory       = factory;
        _spawnPoints   = spawnPoints;
        _spawnInterval = spawnInterval;
    }

    public void Enter()
    {
        Debug.Log("[GameState] -> PlayingState");
        Time.timeScale = 1f;
        _spawnTimer = 0f;
        _fireTimer  = 0f;

        _input.AcceptPauseInput   = true;
        _input.AcceptShootInput   = true;
        _input.AcceptRestartInput = false;
    }

    public void Tick()
    {
        // 1. Spawning
        _spawnTimer += Time.deltaTime;
        if (_spawnTimer >= _spawnInterval)
        {
            _spawnTimer = 0f;
            int       i = Random.Range(0, _spawnPoints.Length);
            Transform p = _spawnPoints[i];
            Enemy e = _factory.SpawnEnemy(p.position, p.rotation);
            if (e != null)
                e.transform.localScale = Vector3.one * Random.Range(0.7f, 1.4f);
        }

        // 2. Aim and fire
        if (_input.IsShootingDown)
        {
            UpdateAim(true);
            _input.ShootCommand?.Execute();
            _fireTimer = _controller.FireRate;
        }
        else if (_input.IsShootingHeld)
        {
            UpdateAim(false);
            
            _fireTimer -= Time.deltaTime;
            if (_fireTimer <= 0f)
            {
                _fireTimer = _controller.FireRate;
                _input.ShootCommand?.Execute();
            }
        }
        else
        {
            _fireTimer = 0f;
        }
    }

    public void PhysicsTick() { } 

    private void UpdateAim(bool isClickDown)
    {
        Transform player = _controller.PlayerTransform;
        if (player == null) return;

        // 1. Find nearest enemy
        GameObject[] all     = GameObject.FindGameObjectsWithTag("Enemy");
        Transform    nearest = null;
        float        minDist = _controller.DetectionRadius;

        foreach (GameObject go in all)
        {
            if (!go.activeInHierarchy) continue;
            float d = Vector3.Distance(player.position, go.transform.position);
            if (d < minDist)
            {
                minDist = d;
                nearest = go.transform;
            }
        }

        Vector3 targetPosition;

        // 2. Determine Look Target
        if (nearest != null)
        {
            targetPosition = nearest.position;
        }
        else
        {
            if (_spawnPoints == null || _spawnPoints.Length == 0) return;

            if (isClickDown)
            {
                _currentGuideIndex = (_currentGuideIndex + 1) % _spawnPoints.Length;
            }

            targetPosition = _spawnPoints[_currentGuideIndex].position;
        }

        // 3. Pure math snap rotation
        Vector3 dir = targetPosition - player.position;
        dir.y = 0f; 
        
        if (dir.sqrMagnitude < 0.001f) return; 

        player.rotation = Quaternion.LookRotation(dir.normalized);
    }

    public void Exit()
    {
        _input.AcceptPauseInput = false;
        _input.AcceptShootInput = false;
        _fireTimer = 0f;
    }
}

public class PausedState : IGameState
{
    private readonly InputHandler _input;
    public PausedState(InputHandler input) => _input = input;

    public void Enter()
    {
        Debug.Log("[GameState] -> PausedState");
        Time.timeScale = 0f;
        _input.AcceptPauseInput   = true;
        _input.AcceptShootInput   = false;
        _input.AcceptRestartInput = false;
    }

    public void Tick() { }
    public void PhysicsTick() { }

    public void Exit()
    {
        Time.timeScale = 1f;
        _input.AcceptPauseInput = false;
    }
}

public class GameOverState : IGameState
{
    private readonly InputHandler _input;
    public GameOverState(InputHandler input) => _input = input;

    public void Enter()
    {
        Debug.Log("[GameState] -> GameOverState");
        Time.timeScale = 0f; // Completely freeze the game
        _input.AcceptPauseInput   = false;
        _input.AcceptShootInput   = false;
        _input.AcceptRestartInput = true; // Allow Restart Command
    }

    public void Tick() { }
    public void PhysicsTick() { }

    public void Exit() => _input.AcceptRestartInput = false;
}