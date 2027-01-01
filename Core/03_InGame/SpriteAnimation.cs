using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace PahlUnity
{
    public class SpriteAnimation : MonoBehaviour
    {
        [SerializeField] SpriteRenderer _Renderer = null;
        [SerializeField] Sprite[] _Sprites = null;
        [SerializeField] bool _Loop = false;
        [SerializeField] float _Interval = 0.1f;
        [SerializeField] bool _StartOnEnable = true;
        [SerializeField] UnityEvent _OnAnimEnd = null;

        public event UnityAction OnAnimEnd { add => _OnAnimEnd.AddListener(value); remove => _OnAnimEnd.RemoveListener(value); }

        const float DefaultPlaySpeed = 1f;

        int mIndex = 0;

        public float Duration
        {
            get
            {
                if (_Sprites == null)
                    return 0f;

                return _Interval * _Sprites.Length;
            }
        }

        public void SetRenderer(SpriteRenderer renderer)
        {
            _Renderer = renderer;
        }

        void OnEnable()
        {
            if (_Renderer == null)
                return;

            if (_StartOnEnable)
                StartAnimation();
        }

        public void StartAnimation(Action onEnd = null)
        {
            StartAnimation(DefaultPlaySpeed, onEnd);
        }

        public void StartAnimation(float speed, Action onEnd = null)
        {
            float playSpeed = speed;
            if (playSpeed <= 0f)
                playSpeed = DefaultPlaySpeed;

            float interval = _Interval / playSpeed;
            mIndex = 0;
            int repeatCount = _Loop ? -1 : _Sprites.Length;
            StopAllCoroutines();
            this.ExRepeatCoroutine(interval, () => _Renderer.sprite = _Sprites[mIndex++ % _Sprites.Length], repeatCount);

            if (!_Loop)
            {
                float delay = interval * repeatCount;
                this.ExDelayedCoroutine(delay, () => { OnEndAnimation(); onEnd?.Invoke(); });
            }
        }

        void OnEndAnimation()
        {
            StopAnimation();
            _OnAnimEnd?.Invoke();
        }

        public void StopAnimation()
        {
            StopAllCoroutines();
            _Renderer.sprite = null;
        }
    }
}

