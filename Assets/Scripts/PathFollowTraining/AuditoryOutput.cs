using UnityEngine;

namespace PathFollowTraining
{
    [System.Serializable]
    public class AuditoryOutput : PathFollowOutput
    {
        protected override bool IsStartDelayed => true;

        [SerializeField]
        private PDPlayMetroData PDPlayMetro;
        [SerializeField]
        private PDStopMetroData PDStopMetro;
        [SerializeField]
        private PDPlayAudioData PDPlayAudio;
        [SerializeField]
        private PDDrumIndexData PDDrumIndex;

        protected override void OnStart()
        {
            PDPlayMetro.Send();
        }

        protected override void OnBegin()
        {
            PDDrumIndex.Send(TrainingIndex);
            PDPlayAudio.Send(true);
        }

        protected override void OnStop()
        {
            PDStopMetro.Send();
            PDPlayAudio.Send(false);
        }

        protected override void OnFinish()
        {
            PDPlayAudio.Send(false);
        }
    }
}
