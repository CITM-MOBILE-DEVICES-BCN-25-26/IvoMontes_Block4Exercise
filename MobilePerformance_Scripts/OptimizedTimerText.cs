using System.Text;
using TMPro;
using UnityEngine;

namespace MobilePerformance
{
    public class OptimizedTimerText : MonoBehaviour
    {
        [SerializeField] private TMP_Text timerText;

        private float elapsedTime;
        private StringBuilder stringBuilder;

        private void Awake()
        {
            if (timerText == null)
            {
                timerText = GetComponent<TMP_Text>();
            }
            stringBuilder = new StringBuilder(32);
        }

        private void Update()
        {
            elapsedTime += Time.deltaTime;

            stringBuilder.Clear();
            stringBuilder.Append("Time: ");

            stringBuilder.AppendFormat("{0:0.00}", elapsedTime);

            timerText.SetText(stringBuilder);
        }
    }
}