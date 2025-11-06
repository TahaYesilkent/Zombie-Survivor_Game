using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class Zombie_Move : MonoBehaviour
{
    public GameObject heart;

    public AudioClip hurtSound;
    public AudioClip deathSound;
    public AudioClip attackGrowlSound;

    private NavMeshAgent agent;
    private GameObject player;
    private AudioSource audioSource;

    private int zombi_health = 3;
    private float distance;
    private bool isDead = false;

    private bool canGrowl = true;
    private const float ATTACK_DISTANCE = 2.5f; // daha gerçekçi saldırı mesafesi
    private float growlCooldown = 5f;

    // 🔥 Yeni: saldırı aralığı kontrolü
    private float attackCooldown = 1.5f;
    private float lastAttackTime = 0f;

    void Start()
    {
        player = GameObject.Find("Player");
        agent = GetComponent<NavMeshAgent>();
        audioSource = GetComponent<AudioSource>();

        if (agent == null)
            Debug.LogError("NavMeshAgent component is missing! Please add it to " + gameObject.name);

        if (audioSource == null)
            Debug.LogError("AudioSource component is missing on " + gameObject.name);
        else
            audioSource.volume = 0.3f;
    }

    void Update()
    {
        if (isDead || agent == null || player == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
            return;

        agent.destination = player.transform.position;
        distance = Vector3.Distance(transform.position, player.transform.position);

        // Tehdit sesi
        if (distance < 5f && canGrowl && !isDead)
            StartCoroutine(PlayGrowlWithDelay());

        // Saldırı menzilindeyse
        if (distance < ATTACK_DISTANCE)
        {
            agent.isStopped = true;
            GetComponentInChildren<Animation>().Play("Zombie_Attack_01");

            // Zaman aralığına göre vur
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                lastAttackTime = Time.time;
                AttackPlayer();
            }
        }
        else
        {
            agent.isStopped = false;
        }
    }

    IEnumerator PlayGrowlWithDelay()
    {
        canGrowl = false;
        float randomDelay = Random.Range(0.5f, 1.5f);
        yield return new WaitForSeconds(randomDelay);

        if (audioSource != null && attackGrowlSound != null && !isDead)
        {
            audioSource.PlayOneShot(attackGrowlSound);
            yield return new WaitForSeconds(attackGrowlSound.length + growlCooldown);
            canGrowl = true;
        }
        else
            canGrowl = true;
    }

    void AttackPlayer()
    {
        if (isDead || player == null) return;

        Player_Control playerControl = player.GetComponent<Player_Control>();
        if (playerControl != null)
        {
            playerControl.TakeDamage(10); // her saldırıda 10 hasar ver
        }
    }

    private void OnCollisionEnter(Collision c)
    {
        if (c.collider.gameObject.tag.Equals("Bullet"))
        {
            zombi_health--;

            if (audioSource != null && hurtSound != null)
                audioSource.PlayOneShot(hurtSound);

            if (zombi_health == 0 && !isDead)
            {
                isDead = true;

                if (agent != null)
                {
                    agent.isStopped = true;
                    agent.enabled = false;
                }

                Vector3 heartSpawnPosition = transform.position;
                heartSpawnPosition.y += 1.5f;
                Instantiate(heart, heartSpawnPosition, Quaternion.identity);

                if (audioSource != null && deathSound != null)
                    audioSource.PlayOneShot(deathSound);

                GetComponentInChildren<Animation>().Play("Zombie_Death_01");
                Destroy(gameObject, 1.667f);
            }
        }
    }
}
