using System.Collections.Generic;
using UnityEngine;

namespace PathFollowTraining
{
    [RequireComponent(typeof(RectTransform))]
    public class TrendGraphUI : MonoBehaviour
    {
        private const int PIXELS_PER_TIME_UNIT = 100;

        [SerializeField]
        private RectTransform content;
        [SerializeField]
        private LineRendererUI groundTruthLine;
        [SerializeField]
        private LineRendererUI patientLine;

        private RectTransform rectTransform;
        private MovementData movement;

        void Start()
        {
            rectTransform = GetComponent<RectTransform>();
        }

        public void DrawGraph(MovementData _movement, IReadOnlyList<float> _patientTrack)
        {
            movement = _movement;

            content.sizeDelta = new(content.sizeDelta.x, _movement.TotalDuration * PIXELS_PER_TIME_UNIT);

            DrawGroundTruth();
            DrawPatientTrack(_patientTrack);
        }

        private void DrawGroundTruth()
        {
            int samplesCount = movement.TotalDuration + 1;
            Vector2[] samples = new Vector2[samplesCount];
            float yRatio = (rectTransform.sizeDelta.x - groundTruthLine.Thickness * 2) / movement.WindowHeight;

            for (int t = 0; t < samplesCount; t++)
            {
                float y = groundTruthLine.Thickness + movement.Evaluate(t, _scaled: true) * yRatio;
                float x = t * PIXELS_PER_TIME_UNIT;
                samples[t] = new(x, y);
            }

            groundTruthLine.SetPoints(samples);
        }

        private void DrawPatientTrack(IReadOnlyList<float> _patientTrack)
        {
            int samplesCount = _patientTrack.Count;
            Vector2[] samples = new Vector2[samplesCount];
            float yRatio = (rectTransform.sizeDelta.x - patientLine.Thickness * 2) / movement.WindowHeight;

            for (int t = 0; t < samplesCount; t++)
            {
                float y = patientLine.Thickness + _patientTrack[t] * yRatio;
                float x = t * PIXELS_PER_TIME_UNIT * Time.fixedDeltaTime;
                samples[t] = new(x, y);
            }

            patientLine.SetPoints(samples);
        }
    }
}
