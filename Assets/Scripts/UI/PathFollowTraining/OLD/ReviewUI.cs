using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PathFollowTraining
{
    public class ReviewUI : MonoBehaviour
    {
        [SerializeField]
        private MenuUI menuUI;
        [SerializeField]
        private GameObject panel;
        [SerializeField]
        private TMP_Text errorText;
        [SerializeField]
        private TrendGraphUI trendGraphUI;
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

        public void StartReview(Patient _patient)
        {
            errorText.text = string.Format("{0:0.00}", _patient.SignedErrorPerc);

            trendGraphUI.DrawGraph(_patient.Track);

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
}
