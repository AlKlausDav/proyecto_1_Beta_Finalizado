using UnityEngine;

public class EnemyStopZone : MonoBehaviour
{
    public float pushBackForce = 1.2f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Enemy1Attack enemy = collision.GetComponent<Enemy1Attack>();

        if (enemy != null)
        {
            enemy.StopAtDangerZone(transform.position.x, pushBackForce);
        }
    }
}