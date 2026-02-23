using UnityEngine;

public class ExplosionFX_Messy : MonoBehaviour
{
    public float duration = 1f;
    float t;

    void OnEnable()
    {
        t = 0f;
    }

    void Update()
    {
        t += Time.deltaTime;
        if (t >= duration) Destroy(gameObject);
    }
}
