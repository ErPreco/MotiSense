using System.Collections.Generic;
using UnityEngine;

namespace Assessment
{
    public class AssessmentMovement : MonoBehaviour
    {
        [SerializeField]
        private Patient patient;
        [SerializeField]
        private VisualOutput visualOutput;
        [SerializeField]
        private HapticOutput hapticOutput;
        [SerializeField]
        private AuditoryOutput auditoryOutput;

        private readonly List<AssessmentOutput> outputs = new();

        public void StartMovement()
        {
            outputs.Clear();
            if (true) outputs.Add(visualOutput);
            if (true) outputs.Add(hapticOutput);
            if (true) outputs.Add(auditoryOutput);

            foreach (AssessmentOutput output in outputs)
            {
                output.Start(patient);
            }
        }

        public void StopMovement()
        {
            foreach (AssessmentOutput output in outputs)
            {
                output.Stop();
            }
        }
    }
}
