using System.Collections.Generic;
using UnityEngine;

namespace Assessment
{
    public class VisualOutput : MonoBehaviour
    {
        private const string TRIGGER_ANIM = "bounce";

        [SerializeField]
        private Patient patient;
        [SerializeField]
        private GameObject targetPositionPrefab;
        [SerializeField]
        private Transform shankPivot;
        [SerializeField, Range(0.1f, 4)]
        private float range = 2.5f;

        private List<Animator> targetAnimators = new();

        void OnEnable()
        {
            patient.OnTargetReached += OnTargetReached;
        }

        public void Initialize()
        {
            Reset();

            for (int i = 0; i < patient.TargetAngles.Count; i++)
            {
                float radAngle = (patient.TargetAngles[i] - 90) * Mathf.PI / 180;
                float x = Mathf.Cos(radAngle);
                float y = Mathf.Sin(radAngle);
                Vector3 localPosition = range * new Vector3(x, y);
                Vector3 position = shankPivot.position + localPosition;

                GameObject targetPosition = Instantiate(targetPositionPrefab, position, Quaternion.identity);
                targetAnimators.Add(targetPosition.GetComponent<Animator>());
            }
        }

        private void OnTargetReached(object _sender, Patient.OnTargetReachedEventArgs _event)
        {
            targetAnimators[_event.TargetIndex].SetTrigger(TRIGGER_ANIM);
        }

        private void Reset()
        {
            if (targetAnimators.Count == 0) return;

            foreach (Animator animator in targetAnimators)
            {
                Destroy(animator.gameObject);
            }

            targetAnimators.Clear();
        }

        void OnDisable()
        {
            patient.OnTargetReached -= OnTargetReached;
        }
    }
}
