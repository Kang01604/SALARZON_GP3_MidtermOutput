using UnityEngine;

public class EnemySpawner_Messy : MonoBehaviour
{
    void Update()
    {
        // Does nothing but exists anyway
        // In a "real project" someone forgot to delete this script
        // Students will likely integrate or remove it during refactor
        if (GameController_Messy.I == null) return;
    }
}
