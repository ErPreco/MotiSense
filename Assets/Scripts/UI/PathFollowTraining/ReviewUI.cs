using TMPro;
using UnityEngine;

namespace PathFollowTraining
{
    public class ReviewUI : ActivablePanelUI
    {
        [SerializeField]
        private TMP_Text errorText;
        [SerializeField]
        private TrendGraphUI trendGraphUI;

        public void StartReview(MovementData _movement, Patient _patient)
        {
            errorText.text = string.Format("{0:0.00}", _patient.SignedErrorPerc);

            trendGraphUI.DrawGraph(_movement, _patient.Track);

            Show();
        }
    }
}
