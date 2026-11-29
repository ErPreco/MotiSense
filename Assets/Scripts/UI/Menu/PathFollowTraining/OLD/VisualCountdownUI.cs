using System.Collections;
using TMPro;
using UnityEngine;

namespace PathFollowTraining
{
    public class VisualCountdownUI : MonoBehaviour
    {
        private const string COUNTDOWN_TRIGGER = "numberPopup";

        [SerializeField]
        private GameObject panel;
        [SerializeField]
        private Animator animator;
        [SerializeField]
        private TMP_Text countdownText;

        void Start()
        {
            panel.SetActive(false);
        }

        public void StartCountdown(int _counts)
        {
            StartCoroutine(CountdownCO(_counts));
        }

        private IEnumerator CountdownCO(int _counts)
        {
            panel.SetActive(true);
            WaitForSeconds waitForSeconds1 = new(1);

            for (int i = _counts; i > 0; i--)
            {
                countdownText.text = i.ToString();
                animator.SetTrigger(COUNTDOWN_TRIGGER);

                yield return waitForSeconds1;
            }

            panel.SetActive(false);
        }
    }
}
