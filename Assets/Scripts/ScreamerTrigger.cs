using System.Collections;
using UnityEngine;

public class ScreamerTrigger : MonoBehaviour
{
    [SerializeField] private GameObject scareImage;
    [SerializeField] private AudioSource scareAudio;
    [SerializeField] private float visibleSeconds = 0.75f;
    [SerializeField] private float cooldownSeconds = 12f;
    [SerializeField] private bool oneShot = true;
    [SerializeField] private bool shakeCamera = true;
    private bool used, coolingDown;
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || coolingDown || (oneShot && used)) return;
        used = true; StartCoroutine(Play());
    }
    private IEnumerator Play()
    {
        coolingDown = true;
        if (scareImage) scareImage.SetActive(true);
        if (scareAudio) scareAudio.Play();
        Camera cam = Camera.main; Vector3 origin = cam ? cam.transform.localPosition : Vector3.zero;
        float elapsed = 0;
        while (elapsed < visibleSeconds)
        {
            elapsed += Time.deltaTime;
            if (shakeCamera && cam) cam.transform.localPosition = origin + Random.insideUnitSphere * 0.035f;
            yield return null;
        }
        if (cam) cam.transform.localPosition = origin;
        if (scareImage) scareImage.SetActive(false);
        yield return new WaitForSeconds(cooldownSeconds); coolingDown = false;
    }
}
