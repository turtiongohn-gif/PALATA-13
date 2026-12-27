using UnityEngine;

[CreateAssetMenu(menuName = "PALATA 13/Story Beat", fileName = "StoryBeat")]
public class StoryBeatData : ScriptableObject
{
    public string beatId;
    public string title;
    [TextArea(3, 10)] public string text;
    [Min(1f)] public float displaySeconds = 5f;
}
