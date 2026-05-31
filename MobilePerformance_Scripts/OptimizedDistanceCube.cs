using UnityEngine;

namespace MobilePerformance
{
    public class OptimizedDistanceCube : MonoBehaviour
    {
        public Transform TransformCached { get; private set; }

        private void Awake()
        {
            TransformCached = transform;
        }

        private void Start()
        {
            if (DistanceLogManager.Instance != null)
            {
                DistanceLogManager.Instance.RegisterCube(this);
            }
        }

        private void OnDestroy()
        {
            if (DistanceLogManager.Instance != null)
            {
                DistanceLogManager.Instance.UnregisterCube(this);
            }
        }
    }
}