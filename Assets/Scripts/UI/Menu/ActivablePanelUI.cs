using UnityEngine;

[System.Serializable]
public abstract class ActivablePanelUI : MonoBehaviour
{
    protected virtual bool StartHide => true;

    [SerializeField]
    private GameObject panel;

    void Start()
    {
        if (StartHide)
        {
            Hide();
        }
        else
        {
            Show();
        }
    }

    public void Show()
    {
        panel.SetActive(true);
    }

    public void Hide()
    {
        panel.SetActive(false);
    }
}
