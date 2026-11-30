using Assessment;
using PathFollowTraining;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class MenuButtonUI : MonoBehaviour
{
    [SerializeField]
    private MenuUI menuUI;

    private Button button;
    private IActivityController activityController;

    void OnEnable()
    {
        if (button == null)
        {
            button = GetComponent<Button>();
        }

        button.onClick.AddListener(GoBackMenu);
    }

    public void SetActiveController(IActivityController _activityController)
    {
        activityController = _activityController;
    }

    private void GoBackMenu()
    {
        activityController.Reset();

        menuUI.Show();
    }

    void OnDisable()
    {
        button.onClick.RemoveListener(GoBackMenu);
    }
}
