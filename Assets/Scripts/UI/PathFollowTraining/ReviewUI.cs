using TMPro;
using UnityEngine;

namespace PathFollowTraining
{
    public class ReviewUI : ActivablePanelUI
    {
        [SerializeField]
        private TrendGraphUI trendGraphUI;
        [SerializeField]
        private TMP_Text errorText;

        public void StartReview(MovementData _movement, Patient _patient)
        {
            trendGraphUI.DrawGraph(_movement, _patient.Track);

            errorText.text = string.Format("{0:0.00}", _patient.SignedErrorPerc);

            Show();
        }
    }
}
