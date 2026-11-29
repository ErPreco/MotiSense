using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PathFollowTraining
{
    public class PathFollowMovement : MonoBehaviour
    {
        [SerializeField]
        private Patient patient;
        [SerializeField]
        private ReviewUI reviewUI;
        [SerializeField]
        private VisualOutput visualOutput;
        [SerializeField]
        private HapticOutput hapticOutput;
        [SerializeField]
        private AuditoryOutput auditoryOutput;

        private MovementData movement;

        public void StartMovement(PathFollowTrainingData _data)
        {
            movement = new(_data.UpDownDuration, _data.HoldingDuration, _data.Reps);

            StartCoroutine(StartMovementCO(_data));
        }

        private IEnumerator StartMovementCO(PathFollowTrainingData _data)
        {
            patient.StartMovement(movement);

            List<PathFollowOutput> outputs = new();
            if (_data.PlayVisual) outputs.Add(visualOutput);
            if (_data.PlayHaptic) outputs.Add(hapticOutput);
            if (_data.PlayAudio) outputs.Add(auditoryOutput);

            foreach (PathFollowOutput output in outputs)
            {
                output.Start(movement, patient);
            }

            float t = 0;
            while (outputs.Any(output => !output.IsFinished))
            {
                foreach (PathFollowOutput output in outputs)
                {
                    if (output.IsFinished) continue;
                    output.Update(t);
                }

                t += Time.deltaTime;
                yield return null;
            }

            patient.StopMovement();

            reviewUI.StartReview(movement, patient);
        }
    }
}
