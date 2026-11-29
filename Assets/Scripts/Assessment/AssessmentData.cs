namespace Assessment
{
    public struct AssessmentData
    {
        public int MaxAngle;
        public int TargetsCount;

        public AssessmentData(int _maxAngle, int _steps)
        {
            MaxAngle = _maxAngle;
            TargetsCount = _steps;
        }
    }
}
