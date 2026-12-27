using UnityEngine;

public class AdaptiveMobileQuality : MonoBehaviour
{
    [SerializeField] private int lowFps = 28;
    [SerializeField] private int highFps = 55;
    [SerializeField] private float sampleSeconds = 4f;
    private float elapsed;
    private int frames;
    private int level;

    private void Awake()
    {
        int memory = SystemInfo.systemMemorySize;
        int cores = SystemInfo.processorCount;
        level = (memory < 3000 || cores <= 4) ? 0 : (memory < 6000 || cores <= 6 ? 1 : 2);
        Apply();
    }

    private void Update()
    {
        frames++;
        elapsed += Time.unscaledDeltaTime;
        if (elapsed < sampleSeconds) return;
        float fps = frames / elapsed;
        if (fps < lowFps && level > 0) { level--; Apply(); }
        else if (fps > highFps && level < 2) { level++; Apply(); }
        elapsed = 0;
        frames = 0;
    }

    private void Apply()
    {
        QualitySettings.SetQualityLevel(level, true);
        Application.targetFrameRate = level == 2 ? 60 : 30;
        QualitySettings.shadowDistance = level == 0 ? 12f : level == 1 ? 22f : 35f;
        QualitySettings.antiAliasing = level == 2 ? 2 : 0;
    }
}