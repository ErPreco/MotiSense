using UnityEngine;

namespace PathFollowTraining
{
    [System.Serializable]
    public class AuditoryOutput : PathFollowOutput
    {
        protected override bool IsStartDelayed => true;

        [SerializeField]
        private PDMetroCountsData PDMetroCounts;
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
            // TODO: send START_DELAY only once at application start (together with on/off application)
            PDMetroCounts.Send(START_DELAY);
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
