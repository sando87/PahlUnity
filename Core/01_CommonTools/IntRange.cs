using System;
using UnityEngine;

namespace PahlUnity
{
    /// <summary>
    /// 인스펙터에서 min~max 범위를 한 줄로 다루기 위한 정수 범위 타입.
    /// min==max이면 고정값, 아니면 GetRandom()이 양끝 포함 랜덤값을 반환한다.
    /// == 사용법 예시 ==
    /// IntRange count = new IntRange(3, 7);
    /// int a = count.GetRandom(); // 3~7 중 하나
    /// int b = count.GetValue(0.5f); // 비율에 맞는 값
    /// </summary>
    [Serializable]
    public struct IntRange
    {
        [SerializeField] private int mMin;
        [SerializeField] private int mMax;

        public int Min => mMin;
        public int Max => mMax;

        public IntRange(int value)
        {
            mMin = value;
            mMax = value;
        }

        public IntRange(int min, int max)
        {
            mMin = min;
            mMax = max;
        }

        public int GetRandom()
        {
            int min = Mathf.Min(mMin, mMax);
            int max = Mathf.Max(mMin, mMax);
            if (min == max)
                return min;

            // Unity Random.Range(int)는 max가 제외이므로 +1 해서 양끝을 포함한다.
            if (max == int.MaxValue)
                return MyUtils.RandomInt(min, max);

            return MyUtils.RandomInt(min, max + 1);
        }

        public int GetValue(float normalized)
        {
            int min = Mathf.Min(mMin, mMax);
            int max = Mathf.Max(mMin, mMax);
            if (min == max)
                return min;

            float t = Mathf.Clamp01(normalized);
            return Mathf.RoundToInt(Mathf.Lerp(min, max, t));
        }

        public override string ToString()
        {
            if (mMin == mMax)
                return mMin.ToString();

            return $"{mMin}~{mMax}";
        }
    }
}
