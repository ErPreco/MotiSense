namespace Assessment
{
    [System.Serializable]
    public abstract class AssessmentOutput
    {
        protected Patient Patient;

        public void Start(Patient _patient)
        {
            Patient = _patient;

            OnStart();
        }

        public void Stop()
        {
            OnStop();
        }

        protected virtual void OnStart() { }
        protected virtual void OnStop() { }
    }
}
