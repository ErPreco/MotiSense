using UnityEngine;

[System.Serializable]
public abstract class ActivableController : MonoBehaviour
{
    protected virtual bool StartHide => true;

    [SerializeField]
    private GameObject content;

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
        content.SetActive(true);
    }

    public void Hide()
    {
        content.SetActive(false);
    }
}
