using UnityEngine;
using UnityEngine.AI;
using System.Collections; // Coroutine için gerekli

public class Zombie_Move : MonoBehaviour
{
    // Obje Referanslarý
    public GameObject heart;

    // Sesler
    public AudioClip hurtSound;         // Hasar aldýðýnda çalacak ses
    public AudioClip deathSound;        // Öldüðünde çalacak ses
    public AudioClip attackGrowlSound;  // Saldýrý menzilinde çalacak tehdit sesi (5f)

    // Özel Deðiþkenler
    private NavMeshAgent agent;
    private GameObject player;
    private AudioSource audioSource;

    // Durum ve Kontrol Deðiþkenleri
    private int zombi_health = 3;
    private float distance;
    private bool isDead = false;

    // Ses Kontrol Deðiþkenleri
    private bool canGrowl = true;        // Sesin çalmaya hazýr olup olmadýðýný kontrol eder
    private const float ATTACK_DISTANCE = 5f; // Saldýrý ve ses menzili
    private float growlCooldown = 5f;     // Ses bittikten sonra ne kadar beklenecek (5 saniye)

    void Start()
    {
        player = GameObject.Find("Player");
        agent = GetComponent<NavMeshAgent>();
        audioSource = GetComponent<AudioSource>(); // AudioSource bileþenini al

        if (agent == null)
        {
            Debug.LogError("NavMeshAgent component is missing! Please add it to " + gameObject.name);
        }

        if (audioSource == null)
        {
            Debug.LogError("AudioSource component is missing on " + gameObject.name);
        }
    }

    void Update()
    {
        // GÜVENLÝK KONTROLÜ: Hareket etmeden önce agent'ýn ve durumun uygunluðunu kontrol et
        if (isDead || agent == null || player == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
        {
            return;
        }

        // 1. Oyuncuya Yönel
        agent.destination = player.transform.position;

        // 2. Mesafeyi Hesapla
        distance = Vector3.Distance(transform.position, player.transform.position);

        // 3. SALDIRI MESAFESÝNDE SES KONTROLÜ (5f)
        if (distance < ATTACK_DISTANCE && canGrowl && !isDead)
        {
            // Eðer saldýrý menzilindeyse ve ses çalmaya hazýrsa, Coroutine'i baþlat
            StartCoroutine(PlayGrowlWithDelay());
        }

        // 4. Saldýrý ve Hareket Kontrolü
        if (distance < ATTACK_DISTANCE)
        {
            agent.isStopped = true; // Yakýn mesafede dur
            GetComponentInChildren<Animation>().Play("Zombie_Attack_01");
        }
        else
        {
            agent.isStopped = false; // Uzaksa devam et
        }
    }

    // Coroutine: Sesi rastgele gecikmeyle çalar ve tekrar çalma süresini kontrol eder
    IEnumerator PlayGrowlWithDelay()
    {
        canGrowl = false; // Hemen sýfýrla, böylece hemen tekrar baþlamaz

        // Rastgele bir gecikme süresi belirle (0.5 ile 1.5 saniye arasýnda)
        float randomDelay = Random.Range(0.5f, 1.5f);
        yield return new WaitForSeconds(randomDelay);

        // Gecikmeden sonra ses çalmaya uygunsa çal
        if (audioSource != null && attackGrowlSound != null && !isDead)
        {
            audioSource.PlayOneShot(attackGrowlSound);

            // Sesin uzunluðu + bekleme süresi kadar sonra tekrar çalmaya izin ver
            float clipLength = attackGrowlSound.length;
            yield return new WaitForSeconds(clipLength + growlCooldown);

            canGrowl = true; // Tekrar çalmaya izin ver
        }
        else
        {
            // Eðer ses dosyasý yoksa veya öldüyse, beklemeden tekrar izin ver
            canGrowl = true;
        }
    }

    private void OnCollisionEnter(Collision c)
    {
        if (c.collider.gameObject.tag.Equals("Bullet"))
        {
            zombi_health--;

            // HASAR ALMA SESÝ
            if (audioSource != null && hurtSound != null)
            {
                audioSource.PlayOneShot(hurtSound);
            }

            if (zombi_health == 0 && !isDead)
            {
                isDead = true;

                // ÖLÜM ANINDA AGENT'I KAPAT
                if (agent != null)
                {
                    agent.isStopped = true;
                    agent.enabled = false;
                }

                // KALBÝ ZOMBÝNÝN BÝRAZ ÜSTÜNDE OLUÞTUR
                Vector3 heartSpawnPosition = transform.position;
                heartSpawnPosition.y += 1.5f; // 1.5 birim yukarýda
                Instantiate(heart, heartSpawnPosition, Quaternion.identity);

                // ÖLÜM SESÝ ve ANIMASYONU
                if (audioSource != null && deathSound != null)
                {
                    audioSource.PlayOneShot(deathSound);
                }
                GetComponentInChildren<Animation>().Play("Zombie_Death_01");

                // Belirlenen süre sonunda zombiyi yok et
                Destroy(gameObject, 1.667f);
            }
        }
    }
}