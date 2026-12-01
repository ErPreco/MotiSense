using UnityEngine;

namespace Assessment
{
    [System.Serializable]
    public class VisualOutput : AssessmentOutput
    {
        private const string TRIGGER_ANIM = "bounce";

        [SerializeField]
        private GameObject targetPositionPrefab;
        [SerializeField]
        private Transform shankPivot;
        [SerializeField, Range(0.1f, 4)]
        private float range = 2.5f;

        private Animator[] targetAnimators;

        protected override void OnStart()
        {
            Patient.OnTargetReached += Patient_OnTargetReached;

            if (targetAnimators == null)
            {
                targetAnimators = new Animator[Patient.TargetAngles.Count];

                for (int i = 0; i < targetAnimators.Length; i++)
                {
                    float radAngle = (Patient.TargetAngles[i] - 90) * Mathf.PI / 180;
                    float x = Mathf.Cos(radAngle);
                    float y = Mathf.Sin(radAngle);
                    Vector3 localPosition = range * new Vector3(x, y);
                    Vector3 position = shankPivot.position + localPosition;

                    GameObject targetPosition = Object.Instantiate(targetPositionPrefab, position, Quaternion.identity);
                    targetAnimators[i] = targetPosition.GetComponent<Animator>();
                }
            }

            for (int i = 0; i < targetAnimators.Length; i++)
            {
                targetAnimators[i].gameObject.SetActive(i < Patient.ActiveTargets);
            }
        }

        private void Patient_OnTargetReached(object _sender, Patient.OnTargetReachedEventArgs _event)
        {
            targetAnimators[_event.TargetIndex].SetTrigger(TRIGGER_ANIM);
        }

        protected override void OnStop()
        {
            Patient.OnTargetReached -= Patient_OnTargetReached;

            foreach (Animator animator in targetAnimators)
            {
                animator.gameObject.SetActive(false);
            }
        }
    }
}
