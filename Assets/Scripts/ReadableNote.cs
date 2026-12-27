using UnityEngine;
using UnityEngine.UI;

public class ReadableNote : MonoBehaviour, IInteractable
{
    [TextArea(3, 10)] [SerializeField] private string noteText = "Пациент №013. Повторное поступление.";
    [SerializeField] private GameObject notePanel;
    [SerializeField] private Text noteLabel;
    [SerializeField] private StoryManager storyManager;
    [SerializeField] private bool revealNurseStory;
    private bool read;
    public string Prompt => "Прочитать записку";

    public void Interact()
    {
        if (notePanel)
        {
            if (noteLabel) noteLabel.text = noteText;
            notePanel.SetActive(true);
        }
        if (!read && revealNurseStory && storyManager) storyManager.PlayNurseStory();
        read = true;
    }

    public void Close() { if (notePanel) notePanel.SetActive(false); }
}