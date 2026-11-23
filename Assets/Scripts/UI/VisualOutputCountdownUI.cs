using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class VisualOutputCountdownUI : MonoBehaviour
{
    private const string COUNTDOWN_TRIGGER = "numberPopup";

    [SerializeField]
    private TMP_Text countdownText;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        countdownText.enabled = false;
    }

    public void StartCountdown(int _counts)
    {
        StartCoroutine(CountdownCO(_counts));
    }

    private IEnumerator CountdownCO(int _counts)
    {
        countdownText.enabled = true;
        WaitForSeconds waitForSeconds1 = new(1);

        for (int i = _counts; i > 0; i--)
        {
            countdownText.text = i.ToString();
            animator.SetTrigger(COUNTDOWN_TRIGGER);

            yield return waitForSeconds1;
        }

        countdownText.enabled = false;
    }
}
