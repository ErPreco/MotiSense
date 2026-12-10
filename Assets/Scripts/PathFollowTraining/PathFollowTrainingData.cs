namespace PathFollowTraining
{
    public struct PathFollowTrainingData
    {
        public int TrainingIndex;
        public bool PlayVisual;
        public bool PlayHaptic;
        public bool PlayAudio;

        public PathFollowTrainingData(int _trainingIndex, bool _playVisual, bool _playHaptic, bool _playAudio)
        {
            TrainingIndex = _trainingIndex;
            PlayVisual = _playVisual;
            PlayHaptic = _playHaptic;
            PlayAudio = _playAudio;
        }
    }
}
