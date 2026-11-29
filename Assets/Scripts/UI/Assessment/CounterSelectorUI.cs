using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public abstract class CounterSelectorUI : MonoBehaviour
{
    public int Value => int.Parse(text.text);
    protected virtual int Min => 0;
    protected virtual int Max => 0;
    protected virtual int Step => 0;

    [SerializeField]
    private Button plusButton;
    [SerializeField]
    private Button minusButton;
    [SerializeField]
    private TMP_Text text;

    void OnEnable()
    {
        plusButton.onClick.AddListener(IncrementAngle);
        minusButton.onClick.AddListener(DecrementAngle);
    }

    private void IncrementAngle()
    {
        int angle = int.Parse(text.text);
        if (angle < Max)
        {
            angle += Step;
        }

        text.text = angle.ToString();
    }

    private void DecrementAngle()
    {
        int angle = int.Parse(text.text);
        if (angle > Min)
        {
            angle -= Step;
        }

        text.text = angle.ToString();
    }

    void OnDisable()
    {
        plusButton.onClick.RemoveListener(IncrementAngle);
        minusButton.onClick.RemoveListener(DecrementAngle);
    }
}
