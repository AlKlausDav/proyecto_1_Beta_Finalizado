using UnityEngine;

public class Boss1Sound : MonoBehaviour
{
    public Transform player;
    public AudioSource bossAudioSource;

    public float startSoundDistance = 12f;
    public float stopSoundDistance = 20f;

    private Boss1Health bossHealth;

    void Start()
    {
        bossHealth = GetComponent<Boss1Health>();

        if (bossAudioSource == null)
        {
            bossAudioSource = GetComponent<AudioSource>();
        }

        if (bossAudioSource != null)
        {
            bossAudioSource.Stop();
        }
    }

    void Update()
    {
        if (player == null || bossAudioSource == null) return;

        if (bossHealth != null && bossHealth.isDead)
        {
            bossAudioSource.Stop();
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= startSoundDistance)
        {
            if (!bossAudioSource.isPlaying)
            {
                bossAudioSource.Play();
            }
        }
        else if (distance >= stopSoundDistance)
        {
            if (bossAudioSource.isPlaying)
            {
                bossAudioSource.Stop();
            }
        }
    }
}