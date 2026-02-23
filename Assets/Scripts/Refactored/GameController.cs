using UnityEngine;

[RequireComponent(typeof(GameplayFactory))]
public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }

    [Header("References")]
    [SerializeField] private GameplayFactory factory;
    [SerializeField] private Transform       playerTransform; 
    [SerializeField] private Transform       firePoint;       
    [SerializeField] private Transform[]     spawnPoints;

    [Header("Tuning")]
    [SerializeField] private float bulletSpeed     = 25f;
    [SerializeField] private float spawnInterval   = 0.6f;
    [SerializeField] private float detectionRadius = 15f; 
    [SerializeField] private float fireRate        = 0.15f; 

    public float DetectionRadius => detectionRadius;
    public float FireRate => fireRate;
    public Transform PlayerTransform => playerTransform;

    private InputHandler  _inputHandler;
    private IGameState    _currentState;
    private PlayingState  _playingState;
    private PausedState   _pausedState;
    private GameOverState _gameOverState;

    public bool IsPlaying => _currentState == _playingState;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (factory == null) 
            factory = GetComponent<GameplayFactory>();

        _inputHandler = gameObject.AddComponent<InputHandler>();

        _playingState  = new PlayingState (this, _inputHandler, factory, spawnPoints, spawnInterval);
        _pausedState   = new PausedState  (_inputHandler);
        _gameOverState = new GameOverState(_inputHandler);

        _inputHandler.ShootCommand   = new ShootCommand  (factory, playerTransform, firePoint, bulletSpeed);
        _inputHandler.PauseCommand   = new PauseCommand  (this);
        _inputHandler.RestartCommand = new RestartCommand();
    }

    private void Start()
    {
        Time.timeScale = 1f;
        TransitionTo(_playingState);
    }

    private void Update()      => _currentState?.Tick();
    private void FixedUpdate() => _currentState?.PhysicsTick();

    private void TransitionTo(IGameState next)
    {
        Debug.Log($"[GameController] {_currentState?.GetType().Name ?? "None"} -> {next.GetType().Name}");
        _currentState?.Exit();
        _currentState = next;
        _currentState.Enter();
    }

    public void TogglePause()
    {
        if      (_currentState == _playingState) TransitionTo(_pausedState);
        else if (_currentState == _pausedState)  TransitionTo(_playingState);
    }

    public void GameOver() => TransitionTo(_gameOverState);
}