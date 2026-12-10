using System.Collections.Generic;
using UnityEngine;

namespace PathFollowTraining
{
    [System.Serializable]
    public class VisualOutput : PathFollowOutput
    {
        protected override bool ZeroCentered => true;
        protected override bool Scaled => true;
        protected override bool HasPendingWork => ballonsTransformQueue.Count > 0;

        [SerializeField]
        private Balloon balloonPrefab;
        [SerializeField]
        private VisualCountdownUI visualCountdownUI;

        private readonly Queue<Transform> ballonsTransformQueue = new();

        protected override void OnBegin()
        {
            visualCountdownUI.StartCountdown(START_DELAY);
        }

        protected override void OnUpdate()
        {
            foreach (Transform balloonTransform in ballonsTransformQueue)
            {
                Vector3 ballonPosition = balloonTransform.position;
                ballonPosition.x -= Movement.Speed * Time.deltaTime;
                balloonTransform.position = ballonPosition;
            }

            float despawnLimit = -MovementOffsetX;
            while (ballonsTransformQueue.Count > 0 && ballonsTransformQueue.Peek().position.x <= despawnLimit)
            {
                Object.Destroy(ballonsTransformQueue.Dequeue().gameObject);
            }
        }

        protected override void OnTick(float _, float _value)
        {
            Vector3 spawnPosition = new(MovementOffsetX, _value, 0);
            Balloon balloon = Object.Instantiate(balloonPrefab, spawnPosition, Quaternion.identity);

            ballonsTransformQueue.Enqueue(balloon.transform);
        }

        protected override void OnStop()
        {
            visualCountdownUI.StopCountdown();
            visualCountdownUI.Hide();

            foreach (Transform balloonTransform in ballonsTransformQueue)
            {
                Object.Destroy(balloonTransform.gameObject);
            }
            ballonsTransformQueue.Clear();
        }
    }
}
