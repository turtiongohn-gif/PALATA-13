using UnityEngine;

public class LocationTrigger : MonoBehaviour
{
    [SerializeField] private string locationId;
    [SerializeField] private string locationTitle;
    [TextArea(2, 5)] [SerializeField] private string arrivalText;
    [SerializeField] private StoryManager story;
    [SerializeField] private bool advancePatientStory = true;
    private bool triggered;
    private void OnTriggerEnter(Collider other)
    {
        if (triggered || !other.CompareTag("Player")) return;
        triggered = true;
        Debug.Log("PALATA 13: " + locationId + " — " + locationTitle + ". " + arrivalText);
        if (story && advancePatientStory) story.PlayPatientStory();
    }
}
