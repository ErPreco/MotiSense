using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PathFollowTraining
{
    public class KneeMovement : MonoBehaviour
    {
        [SerializeField]
        private VerticalMovementSO movement;
        [SerializeField]
        private Patient patient;
        [SerializeField]
        private ReviewUI reviewUI;
        [SerializeField]
        private VisualMovementOutput visualMovementOutput;
        [SerializeField]
        private HapticMovementOutput hapticMovementOutput;
        [SerializeField]
        private AuditoryMovementOutput auditoryMovementOutput;

        public void StartMovement(bool _playVisual, bool _playHaptic, bool _playAudio)
        {
            StartCoroutine(StartMovementCO(_playVisual, _playHaptic, _playAudio));
        }

        private IEnumerator StartMovementCO(bool _playVisual, bool _playHaptic, bool _playAudio)
        {
            patient.StartMovement();

            List<MovementOutput> outputs = new();
            if (_playVisual) outputs.Add(visualMovementOutput);
            if (_playHaptic) outputs.Add(hapticMovementOutput);
            if (_playAudio) outputs.Add(auditoryMovementOutput);

            foreach (MovementOutput output in outputs)
            {
                output.Start(movement, patient);
            }

            float t = 0;
            while (outputs.Any(output => !output.IsFinished))
            {
                foreach (MovementOutput output in outputs)
                {
                    if (output.IsFinished) continue;
                    output.Update(t);
                }

                t += Time.deltaTime;
                yield return null;
            }

            patient.StopMovement();

            reviewUI.StartReview(patient);
        }
    }
}
