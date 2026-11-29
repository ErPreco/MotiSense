namespace PathFollowTraining
{
    public struct PathFollowTrainingData
    {
        public int UpDownDuration;
        public int HoldingDuration;
        public int Reps;
        public bool PlayVisual;
        public bool PlayHaptic;
        public bool PlayAudio;

        public PathFollowTrainingData(int _upDownDuration, int _holdingDuration, int _reps, bool _playVisual, bool _playHaptic, bool _playAudio)
        {
            UpDownDuration = _upDownDuration;
            HoldingDuration = _holdingDuration;
            Reps = _reps;
            PlayVisual = _playVisual;
            PlayHaptic = _playHaptic;
            PlayAudio = _playAudio;
        }
    }
}
