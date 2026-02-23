using UnityEngine;

public class Enemy_Messy : MonoBehaviour
{
    public float hp = 3f;
    public float speed = 3f;

    Transform player;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (GameController_Messy.I == null) return;
        if (GameController_Messy.I.gameState != 1) return;

        if (player == null) return;

        // No separation of concerns
        transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        transform.LookAt(player.position);

        // Random "bug fix" teleport
        if (transform.position.y < -50f) transform.position = Vector3.zero;
    }

    void OnCollisionEnter(Collision c)
    {
        Bullet_Messy b = c.gameObject.GetComponent<Bullet_Messy>();
        if (b != null)
        {
            hp -= 1f;
            if (hp <= 0)
            {
                Instantiate(GameController_Messy.I.explosionPrefab, transform.position, Quaternion.identity);
                Destroy(gameObject);
            }
        }
    }
}
