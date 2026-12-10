using System.Collections;
using TMPro;
using UnityEngine;

namespace PathFollowTraining
{
    public class VisualCountdownUI : ActivablePanelUI
    {
        private const string COUNTDOWN_TRIGGER = "numberPopup";

        [SerializeField]
        private Animator animator;
        [SerializeField]
        private TMP_Text countdownText;

        public void StartCountdown(int _counts)
        {
            StartCoroutine(CountdownCO(_counts));
        }

        public void StopCountdown()
        {
            StopAllCoroutines();
        }

        private IEnumerator CountdownCO(int _counts)
        {
            Show();

            WaitForSeconds waitForSeconds1 = new(1);

            for (int i = _counts; i > 0; i--)
            {
                countdownText.text = i.ToString();
                animator.SetTrigger(COUNTDOWN_TRIGGER);

                yield return waitForSeconds1;
            }

            Hide();
        }
    }
}
