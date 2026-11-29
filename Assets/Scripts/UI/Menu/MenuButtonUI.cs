using Assessment;
using PathFollowTraining;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class MenuButtonUI : MonoBehaviour
{
    [SerializeField]
    private MenuUI menuUI;
    // TODO: ref to one that is populated with the selected activity, not all UI panels
    [SerializeField]
    private AssessmentController assessmentController;
    [SerializeField]
    private PathFollowTrainingController pathFollowTrainingController;
    [SerializeField]
    private VisualCountdownUI visualCountdownUI;
    [SerializeField]
    private ReviewUI reviewUI;

    private Button button;

    void OnEnable()
    {
        if (button == null)
        {
            button = GetComponent<Button>();
        }

        button.onClick.AddListener(GoBackMenu);
    }

    private void GoBackMenu()
    {
        assessmentController.Hide();
        pathFollowTrainingController.Hide();
        visualCountdownUI.Hide();
        reviewUI.Hide();

        menuUI.Show();
    }

    void OnDisable()
    {
        button.onClick.RemoveListener(GoBackMenu);
    }
}
