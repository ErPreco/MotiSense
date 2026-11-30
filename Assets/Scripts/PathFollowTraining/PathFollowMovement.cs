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
        // [SerializeField]
        // private ReviewUI reviewUI;
        [SerializeField]
        private VisualOutput visualOutput;
        [SerializeField]
        private HapticOutput hapticOutput;
        [SerializeField]
        private AuditoryOutput auditoryOutput;

        private bool stopMovement;

        public async Awaitable<bool> StartMovement(PathFollowTrainingData _data, MovementData _movement)
        {
            stopMovement = false;
            patient.StartMovement(_movement);

            List<PathFollowOutput> outputs = new();
            if (_data.PlayVisual) outputs.Add(visualOutput);
            if (_data.PlayHaptic) outputs.Add(hapticOutput);
            if (_data.PlayAudio) outputs.Add(auditoryOutput);

            foreach (PathFollowOutput output in outputs)
            {
                output.Start(_movement, patient);
            }

            float t = 0;
            while (outputs.Any(output => !output.IsFinished))
            {
                if (stopMovement)
                {
                    foreach (PathFollowOutput output in outputs)
                    {
                        output.Stop();
                    }
                    return false;
                }

                foreach (PathFollowOutput output in outputs)
                {
                    if (output.IsFinished) continue;
                    output.Update(t);
                }

                t += Time.deltaTime;
                await Awaitable.NextFrameAsync();
            }

            patient.StopMovement();

            return true;
        }

        public void StopMovement()
        {
            stopMovement = true;
        }
    }
}
