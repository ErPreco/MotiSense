using UnityEngine;

namespace PathFollowTraining
{
    [CreateAssetMenu(menuName = "Path Follow Training")]
    public class PathFollowTrainingSO : ScriptableObject
    {
        public string Name;
        public int AscendDuration;
        public int HoldDuration;
        public int DescendDuration;
        public int RestDuration;
        public int Reps;
    }
}
