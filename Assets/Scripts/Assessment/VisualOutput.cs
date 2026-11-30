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

        private Animator[] targetAnimators;

        void OnEnable()
        {
            patient.OnTargetReached += OnTargetReached;
        }

        public void Initialize()
        {
            if (targetAnimators == null)
            {
                targetAnimators = new Animator[patient.TargetAngles.Count];

                for (int i = 0; i < targetAnimators.Length; i++)
                {
                    float radAngle = (patient.TargetAngles[i] - 90) * Mathf.PI / 180;
                    float x = Mathf.Cos(radAngle);
                    float y = Mathf.Sin(radAngle);
                    Vector3 localPosition = range * new Vector3(x, y);
                    Vector3 position = shankPivot.position + localPosition;

                    GameObject targetPosition = Instantiate(targetPositionPrefab, position, Quaternion.identity);
                    targetAnimators[i] = targetPosition.GetComponent<Animator>();
                }
            }

            for (int i = 0; i < targetAnimators.Length; i++)
            {
                targetAnimators[i].gameObject.SetActive(i < patient.ActiveTargets);
            }
        }

        public void Reset()
        {
            foreach (Animator animator in targetAnimators)
            {
                animator.gameObject.SetActive(false);
            }
        }

        private void OnTargetReached(object _sender, Patient.OnTargetReachedEventArgs _event)
        {
            targetAnimators[_event.TargetIndex].SetTrigger(TRIGGER_ANIM);
        }

        void OnDisable()
        {
            patient.OnTargetReached -= OnTargetReached;
        }
    }
}
