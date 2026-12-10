using PathFollowTraining;
using UnityEngine;

public class PureDataConfig : MonoBehaviour
{
    [SerializeField]
    private PDEnableData PDEnable;
    [SerializeField]
    private PDMetroCountsData PDMetroCounts;

    void Awake()
    {
        PDEnable.Send(true);
        PDMetroCounts.Send(PathFollowOutput.START_DELAY);
    }

    void OnApplicationQuit()
    {
        PDEnable.Send(false);
    }
}
