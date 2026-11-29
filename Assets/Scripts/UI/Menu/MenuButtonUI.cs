using Assessment;
using PathFollowTraining;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class MenuButtonUI : MonoBehaviour
{
    [SerializeField]
    private MenuUI menuUI;
    [SerializeField]
    private AssessmentController assessmentController;
    [SerializeField]
    private PathFollowTrainingController pathFollowTrainingController;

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
        menuUI.Show();
    }

    void OnDisable()
    {
        button.onClick.RemoveListener(GoBackMenu);
    }
}
