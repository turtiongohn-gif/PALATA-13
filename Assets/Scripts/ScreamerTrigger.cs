using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreamerTrigger : MonoBehaviour
{
    [SerializeField] private GameObject scareImage;
    [SerializeField] private Text scareLabel;
    [SerializeField] private string scareMessage = "ОН ЗДЕСЬ";
    [SerializeField] private AudioSource scareAudio;
    [SerializeField] private float visibleSeconds = 0.75f;
    [SerializeField] private float cooldownSeconds = 12f;
    [SerializeField] private bool oneShot = true;
    [SerializeField] private bool shakeCamera = true;
    private bool used, coolingDown;

    private void Awake()
    {
        if (scareAudio) return;
        scareAudio = gameObject.AddComponent<AudioSource>();
        scareAudio.playOnAwake = false; scareAudio.spatialBlend = 0f; scareAudio.volume = 0.8f;
        const int rate = 22050; int count = rate;
        float[] samples = new float[count];
        float pitchSeed = Random.Range(42f, 85f);
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            float envelope = Mathf.Clamp01(1f - t) * Mathf.Clamp01(t * 18f);
            float low = Mathf.Sin(2f * Mathf.PI * (pitchSeed + 22f * Mathf.Sin(t * 9f)) * t);
            float noise = Random.Range(-1f, 1f);
            samples[i] = (low * 0.55f + noise * 0.45f) * envelope * 0.65f;
        }
        AudioClip clip = AudioClip.Create("PALATA13 procedural scare sting", count, 1, rate, false);
        clip.SetData(samples, 0); scareAudio.clip = clip;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || coolingDown || (oneShot && used)) return;
        used = true; StartCoroutine(Play());
    }

    private IEnumerator Play()
    {
        coolingDown = true;
        if (scareLabel) scareLabel.text = scareMessage;
        if (scareImage) scareImage.SetActive(true);
        if (scareAudio) { scareAudio.pitch = Random.Range(0.82f, 1.18f); scareAudio.Play(); }
        Camera cam = Camera.main; Vector3 origin = cam ? cam.transform.localPosition : Vector3.zero;
        float elapsed = 0f;
        while (elapsed < visibleSeconds)
        {
            elapsed += Time.deltaTime;
            if (shakeCamera && cam) cam.transform.localPosition = origin + Random.insideUnitSphere * 0.035f;
            yield return null;
        }
        if (cam) cam.transform.localPosition = origin;
        if (scareImage) scareImage.SetActive(false);
        yield return new WaitForSeconds(cooldownSeconds);
        coolingDown = false;
    }
}
