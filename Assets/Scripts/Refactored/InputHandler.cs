using UnityEngine;

// Command Invoker: reads raw Unity input and delegates to the appropriate ICommand.
// GameController must NOT contain any raw Input checks for gameplay actions.
public class InputHandler : MonoBehaviour
{
    // Commands are assigned by GameController after construction
    public ICommand ShootCommand   { get; set; }
    public ICommand PauseCommand   { get; set; }
    public ICommand RestartCommand { get; set; }

    // Flags set by each state via Enter()/Exit()
    public bool AcceptPauseInput   { get; set; }
    public bool AcceptShootInput   { get; set; }
    public bool AcceptRestartInput { get; set; }

    // Properties read by PlayingState for continuous/tap firing
    public bool IsShootingDown => AcceptShootInput && Input.GetMouseButtonDown(0);
    public bool IsShootingHeld => AcceptShootInput && Input.GetMouseButton(0);

    private void Update()
    {
        // Pause / Resume — only valid during Playing or Paused states
        if (AcceptPauseInput && Input.GetKeyDown(KeyCode.Escape))
            PauseCommand?.Execute();

        // Restart — only valid during GameOver state
        if (AcceptRestartInput && Input.GetKeyDown(KeyCode.R))
            RestartCommand?.Execute();
            
        // NOTE: ShootCommand is intentionally NOT executed here anymore. 
        // It is handled by PlayingState.Tick() to support fire-rate cooldowns and auto-aiming.
    }
}