using UnityEngine;

namespace Assessment
{
    public class AuditoryOutput : MonoBehaviour
    {
        [SerializeField]
        private Patient patient;
        [SerializeField]
        private PDBellIndex PDBellIndex;
        private

        void OnEnable()
        {
            patient.OnTargetReached += OnTargetReached;
        }

        private void OnTargetReached(object _sender, Patient.OnTargetReachedEventArgs _event)
        {
            PDBellIndex.Send(_event.TargetIndex);
        }

        void OnDisable()
        {
            patient.OnTargetReached -= OnTargetReached;
        }
    }
}
