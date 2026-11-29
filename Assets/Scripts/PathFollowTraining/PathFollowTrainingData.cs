namespace PathFollowTraining
{
    public struct PathFollowTrainingData
    {
        public int UpDownDuration;
        public int HoldingDuration;
        public int Reps;

        public PathFollowTrainingData(int _upDownDuration, int _holdingDuration, int _reps)
        {
            UpDownDuration = _upDownDuration;
            HoldingDuration = _holdingDuration;
            Reps = _reps;
        }
    }
}
