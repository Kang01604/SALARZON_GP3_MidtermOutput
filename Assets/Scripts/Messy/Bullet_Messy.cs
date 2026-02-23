using UnityEngine;

public class Bullet_Messy : MonoBehaviour
{
    float life = 2.5f;
    float t;

    void OnEnable()
    {
        t = 0f;
    }

    void Update()
    {
        t += Time.deltaTime;
        if (t >= life) Destroy(gameObject);
    }

    void OnCollisionEnter(Collision c)
    {
        if (GameController_Messy.I != null)
            Instantiate(GameController_Messy.I.explosionPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
