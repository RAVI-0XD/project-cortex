using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class CanvasGroupInteractive : MonoBehaviour
{
    [SerializeField] private bool startInteractable = false;
    private CanvasGroup group;

    private void OnEnable()
    {
        group = GetComponent<CanvasGroup>();

        if (startInteractable)
        {
            group.interactable = true;
            group.blocksRaycasts = true;
        }
        else
        {
            group.interactable = false;
            group.blocksRaycasts = false;
        }
    }

    public void ToggleInteractivity()
    {
        group.interactable = !group.interactable;
        group.blocksRaycasts = !group.blocksRaycasts;
    }
    public void SetInteractivity(bool isInteractable)
    {
        group.interactable = isInteractable;
        group.blocksRaycasts = isInteractable;
    }
}