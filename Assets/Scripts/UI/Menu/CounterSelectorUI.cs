using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public abstract class CounterSelectorUI : MonoBehaviour
{
    public int Value { get { return int.Parse(text.text); } private set { text.text = value.ToString(); } }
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

    void Start()
    {
        Value = Mathf.Clamp(Value, Min, Max);
    }

    private void IncrementAngle()
    {
        int angle = int.Parse(text.text);
        if (angle < Max)
        {
            angle += Step;
        }

        Value = angle;
    }

    private void DecrementAngle()
    {
        int angle = int.Parse(text.text);
        if (angle > Min)
        {
            angle -= Step;
        }

        Value = angle;
    }

    void OnDisable()
    {
        plusButton.onClick.RemoveListener(IncrementAngle);
        minusButton.onClick.RemoveListener(DecrementAngle);
    }
}
