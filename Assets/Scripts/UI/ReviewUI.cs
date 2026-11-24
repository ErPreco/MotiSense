using UnityEngine;
using UnityEngine.UI;

public class ReviewUI : MonoBehaviour
{
    [SerializeField]
    private MenuUI menuUI;
    [SerializeField]
    private GameObject panel;
    [SerializeField]
    private Button menuButton;

    void OnEnable()
    {
        menuButton.onClick.AddListener(GoToMenu);
    }

    void Start()
    {
        Hide();
    }

    public void StartReview()
    {
        Show();
    }

    private void GoToMenu()
    {
        Hide();
        menuUI.Open();
    }

    private void Show()
    {
        panel.SetActive(true);
    }

    private void Hide()
    {
        panel.SetActive(false);
    }

    void OnDisable()
    {
        menuButton.onClick.RemoveListener(GoToMenu);
    }
}
