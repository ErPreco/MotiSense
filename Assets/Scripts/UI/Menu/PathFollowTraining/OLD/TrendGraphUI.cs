using System.Collections.Generic;
using UnityEngine;

namespace PathFollowTraining
{
    public class TrendGraphUI : MonoBehaviour
    {
        // [SerializeField]
        // private VerticalMovementSO movement;
        [SerializeField]
        private RectTransform content;
        [SerializeField]
        private LineRendererUI groundTruthLine;
        [SerializeField]
        private LineRendererUI patientLine;

        public void DrawGraph(IReadOnlyList<float> _patientTrack)
        {
            DrawGroundTruth();
            DrawPatientTrack(_patientTrack);

            content.sizeDelta = new(100, content.sizeDelta.y);
            // content.sizeDelta = new((movement.TotalDuration + 1) * 100, content.sizeDelta.y);
        }

        private void DrawGroundTruth()
        {
            // uint samplesCount = movement.TotalDuration + 1;
            // Vector2[] samples = new Vector2[samplesCount];
            // float yRatio = (content.sizeDelta.y - groundTruthLine.Thickness * 2) / movement.WindowHeight;

            // for (int t = 0; t < samplesCount; t++)
            // {
            //     float y = groundTruthLine.Thickness + movement.Evaluate(t) * yRatio;
            //     float x = t * 100;
            //     samples[t] = new(x, y);
            // }

            // groundTruthLine.SetPoints(samples);
        }

        private void DrawPatientTrack(IReadOnlyList<float> _patientTrack)
        {
            // int samplesCount = _patientTrack.Count;
            // Vector2[] samples = new Vector2[samplesCount];
            // float yRatio = (content.sizeDelta.y - groundTruthLine.Thickness * 2) / movement.WindowHeight;

            // for (int t = 0; t < samplesCount; t++)
            // {
            //     float y = groundTruthLine.Thickness + _patientTrack[t] * yRatio;
            //     float x = t * 100 * Time.fixedDeltaTime;
            //     samples[t] = new(x, y);
            // }

            // patientLine.SetPoints(samples);
        }
    }
}
