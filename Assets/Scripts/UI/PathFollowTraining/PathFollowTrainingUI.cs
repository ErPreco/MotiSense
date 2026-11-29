using UnityEngine;
using UnityEngine.UI;

public class PathFollowTrainingUI : ActivablePanelUI
{
    [SerializeField]
    private Button startButton;

    void OnEnable()
    {
        startButton.onClick.AddListener(StartAssessment);
    }

    private void StartAssessment()
    {
        Hide();
    }

    void OnDisable()
    {
        startButton.onClick.RemoveListener(StartAssessment);
    }
}
