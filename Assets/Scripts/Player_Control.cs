using UnityEngine;
using UnityEngine.UI;

public class Player_Control : MonoBehaviour
{
    // Obje ve Konumlar
    public Transform BulletLoc;
    public GameObject Bullet;
    public GameObject Burst;
    public Image healthImage;

    // Sesler ÝÇÝN YENÝ DEÐÝÞKENLER
    public AudioClip shootSound;     // Atýþ sesi dosyasý
    private AudioSource audioSource; // Ses bileþenine eriþim

    // Durum Deðiþkenleri
    private float healthValue = 100f;

    void Start()
    {
        // AudioSource bileþenini al (Oyuncu objesinde olmalý)
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            Debug.LogError("Player AudioSource component is missing! Please add it to the Player.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            // YENÝ KOD: Mermi fýrlatýlmadan önce sesi çal
            if (audioSource != null && shootSound != null)
            {
                audioSource.PlayOneShot(shootSound);
            }

            // Mermi ve Patlama Efektini Oluþtur
            GameObject go = Instantiate(Bullet, BulletLoc.position, BulletLoc.rotation) as GameObject;
            GameObject goBurst = Instantiate(Burst, BulletLoc.position, BulletLoc.rotation) as GameObject;

            go.GetComponent<Rigidbody>().linearVelocity = BulletLoc.transform.forward * 10f;

            // Mermi ve patlama efektini yok et
            Destroy(go.gameObject, 2f);
            Destroy(goBurst.gameObject, 2f);
        }
    }


    private void OnCollisionEnter(Collision c)
    {
        if (c.collider.gameObject.tag.Equals("zombi"))
        {
            Debug.Log("Zombie Attack Complate");
            healthValue -= 10;
            float x = healthValue / 100;
            healthImage.fillAmount = x;
            healthImage.color = Color.Lerp(Color.red, Color.green, x);
        }
    }


    public void TakeDamage(float amount)
    {
        healthValue -= amount;
        healthValue = Mathf.Clamp(healthValue, 0, 100);

        float x = healthValue / 100;
        healthImage.fillAmount = x;
        healthImage.color = Color.Lerp(Color.red, Color.green, x);

        Debug.Log("Oyuncu hasar aldý! Kalan can: " + healthValue);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag.Equals("Heart"))
        {
            healthValue = Mathf.Min(100f, healthValue + 10); // Caný 100'ü geçmeyecek þekilde tazele
            float x = healthValue / 100;
            healthImage.fillAmount = x;
            healthImage.color = Color.Lerp(Color.red, Color.green, x);

            // Kalbi yok et
            Destroy(other.gameObject);
        }
    }
}