using UnityEngine;

namespace Assessment
{
    [System.Serializable]
    public class AuditoryOutput : AssessmentOutput
    {
        [SerializeField]
        private PDToggleAudioData PDPlayBells;
        [SerializeField]
        private PDBellIndexData PDBellIndex;

        protected override void OnStart()
        {
            Patient.OnTargetReached += OnTargetReached;

            PDPlayBells.Send(true);
        }

        private void OnTargetReached(object _sender, Patient.OnTargetReachedEventArgs _event)
        {
            PDBellIndex.Send(_event.TargetIndex);
        }

        protected override void OnStop()
        {
            Patient.OnTargetReached -= OnTargetReached;

            PDPlayBells.Send(false);
        }
    }
}
