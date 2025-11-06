using UnityEngine;

public class DayNightSound : MonoBehaviour
{
    [Header("Ses Klipleri")]
    public AudioClip dayTimeSound;     // Gündüz sesi
    public AudioClip nightTimeSound;   // Gece sesi

    [Header("Ayarlar")]
    public Transform sunTransform;     // Güneş objesi (dönmekte olan)
    public Vector3 rotationCenter = new Vector3(250f, 0, 250f); // Güneşin döndüğü merkez

    private AudioSource audioSource;
    private bool isDay;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogError("AudioSource eksik! Lütfen " + gameObject.name + " objesine ekleyin.");
            return;
        }

        
        audioSource.volume = 0.5f;

        if (sunTransform == null)
        {
            Debug.LogError("Sun Transform atanmadı!");
            return;
        }

        // Başlangıç durumunu ayarla
        CheckAndSetInitialState();
    }


    void Update()
    {
        if (sunTransform == null) return;

        float yPos = sunTransform.position.y;

        if (yPos > rotationCenter.y && !isDay)
        {
            // Gece → Gündüz
            PlaySound(dayTimeSound);
            isDay = true;
            Debug.Log(" GÜNDÜZ BAŞLADI");
        }
        else if (yPos <= rotationCenter.y && isDay)
        {
            // Gündüz → Gece
            PlaySound(nightTimeSound);
            isDay = false;
            Debug.Log(" GECE BAŞLADI");
        }
    }

    void CheckAndSetInitialState()
    {
        if (sunTransform.position.y > rotationCenter.y)
        {
            isDay = true;
            PlaySound(dayTimeSound);
        }
        else
        {
            isDay = false;
            PlaySound(nightTimeSound);
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (clip == null || audioSource == null) return;

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.loop = true;
        audioSource.Play();
    }
}
