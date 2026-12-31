using System;
using UnityEngine;

namespace PahlUnity
{
    /// <summary>
    /// 인스펙터에서 min~max 범위를 한 줄로 다루기 위한 실수 범위 타입.
    /// min==max이면 고정값, 아니면 GetRandom()이 양끝 포함 랜덤값을 반환한다.
    /// == 사용법 예시 ==
    /// FloatRange interval = new FloatRange(0.6f, 1.4f);
    /// float a = interval.GetRandom(); // 0.6~1.4 사이 값
    /// float b = interval.GetValue(0.5f); // 비율에 맞는 값
    /// </summary>
    [Serializable]
    public struct FloatRange
    {
        [SerializeField] private float mMin;
        [SerializeField] private float mMax;

        public float Min => mMin;
        public float Max => mMax;

        public FloatRange(float value)
        {
            mMin = value;
            mMax = value;
        }

        public FloatRange(float min, float max)
        {
            mMin = min;
            mMax = max;
        }

        public float GetRandom()
        {
            return GetValue(MyUtils.RandomNormalizedFloat());
        }

        public float GetValue(float normalized)
        {
            float min = Mathf.Min(mMin, mMax);
            float max = Mathf.Max(mMin, mMax);
            if (Mathf.Approximately(min, max))
                return min;

            float t = Mathf.Clamp01(normalized);
            return Mathf.Lerp(min, max, t);
        }

        public override string ToString()
        {
            if (Mathf.Approximately(mMin, mMax))
                return mMin.ToString();

            return $"{mMin}~{mMax}";
        }
    }
}
