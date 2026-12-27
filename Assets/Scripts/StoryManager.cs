using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class StoryManager : MonoBehaviour
{
    [SerializeField] private StoryBeatData[] patientStory;
    [SerializeField] private StoryBeatData[] nurseStory;
    [SerializeField] private GameObject panel;
    [SerializeField] private Text titleLabel;
    [SerializeField] private Text bodyLabel;
    private int patientIndex, nurseIndex;
    private Coroutine activeRoutine;

    public void PlayPatientStory() { PlayNext(patientStory, ref patientIndex); }
    public void PlayNurseStory() { PlayNext(nurseStory, ref nurseIndex); }
    public void PlayBeat(string id)
    {
        StoryBeatData beat = Find(patientStory, id);
        if (!beat) beat = Find(nurseStory, id);
        Show(beat);
    }
    private StoryBeatData Find(StoryBeatData[] beats, string id)
    {
        if (beats == null) return null;
        foreach (var beat in beats) if (beat && beat.beatId == id) return beat;
        return null;
    }
    private void PlayNext(StoryBeatData[] beats, ref int index)
    {
        if (beats == null || index >= beats.Length) return;
        Show(beats[index++]);
    }
    private void Show(StoryBeatData beat)
    {
        if (!beat) return;
        if (activeRoutine != null) StopCoroutine(activeRoutine);
        if (panel) panel.SetActive(true);
        if (titleLabel) titleLabel.text = beat.title;
        if (bodyLabel) bodyLabel.text = beat.text;
        activeRoutine = StartCoroutine(HideAfter(beat.displaySeconds));
    }
    private IEnumerator HideAfter(float seconds)
    {
        yield return new WaitForSecondsRealtime(Mathf.Max(1f, seconds));
        if (panel) panel.SetActive(false);
        activeRoutine = null;
    }
}
