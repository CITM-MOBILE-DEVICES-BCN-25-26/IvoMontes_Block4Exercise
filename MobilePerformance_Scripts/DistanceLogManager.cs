using System.Text;
using UnityEngine;

namespace MobilePerformance
{
    public class DistanceLogManager : MonoBehaviour
    {
        public static DistanceLogManager Instance { get; private set; }

        private StringBuilder stringBuilder;
        private System.Collections.Generic.List<OptimizedDistanceCube> activeCubes;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);

            stringBuilder = new StringBuilder(4096);
            activeCubes = new System.Collections.Generic.List<OptimizedDistanceCube>();
        }

        public void RegisterCube(OptimizedDistanceCube cube) => activeCubes.Add(cube);
        public void UnregisterCube(OptimizedDistanceCube cube) => activeCubes.Remove(cube);

        private void LateUpdate()
        {
            if (activeCubes.Count == 0) return;

            stringBuilder.Clear();
            stringBuilder.AppendLine("--- DISTANCE REPORT ---");

            for (int i = 0; i < activeCubes.Count; i++)
            {
                var cubeA = activeCubes[i];
                Vector3 posA = cubeA.TransformCached.position;

                for (int j = 0; j < activeCubes.Count; j++)
                {
                    if (i == j) continue;

                    var cubeB = activeCubes[j];
                    float distance = Vector3.Distance(posA, cubeB.TransformCached.position);

                    stringBuilder.Append("Cube ").Append(cubeA.name).Append(" to ").Append(cubeB.name).Append(": ").Append(distance.ToString("F2")).AppendLine();
                }
            }
            Debug.LogWarning(stringBuilder.ToString());
        }
    }
}