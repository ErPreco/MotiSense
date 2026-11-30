using UnityEngine;

namespace Assessment
{
    public class AuditoryOutput : MonoBehaviour
    {
        [SerializeField]
        private Patient patient;
        [SerializeField]
        private PDPlayBells PDPlayBells;
        [SerializeField]
        private PDBellIndex PDBellIndex;

        void OnEnable()
        {
            patient.OnTargetReached += OnTargetReached;

            PDPlayBells.Send(true);
        }

        private void OnTargetReached(object _sender, Patient.OnTargetReachedEventArgs _event)
        {
            PDBellIndex.Send(_event.TargetIndex);
        }

        void OnDisable()
        {
            patient.OnTargetReached -= OnTargetReached;

            PDPlayBells.Send(false);
        }
    }
}
