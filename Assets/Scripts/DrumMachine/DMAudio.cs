using UnityEngine;

public class DMAudio : MonoBehaviour
{
    [SerializeField]
    private DMPatient patient;
    [SerializeField]
    private PDBellIndex PDBellIndex;
    private

    void OnEnable()
    {
        patient.OnTargetReached += OnTargetReached;
    }

    private void OnTargetReached(object _sender, DMPatient.OnTargetReachedEventArgs _event)
    {
        PDBellIndex.Send(_event.TargetIndex);
    }

    void OnDisable()
    {
        patient.OnTargetReached -= OnTargetReached;
    }
}
