using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReviewUI : MonoBehaviour
{
    [SerializeField]
    private MenuUI menuUI;
    [SerializeField]
    private Patient patient;
    [SerializeField]
    private GameObject panel;
    [SerializeField]
    private TMP_Text errorText;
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
        float error = patient.Errors.Average();
        errorText.text = string.Format("{0:0.00}", error);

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
