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

        int mIndex = 0;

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
            mIndex = 0;
            int repeatCount = _Loop ? -1 : _Sprites.Length;
            StopAllCoroutines();
            this.ExRepeatCoroutine(_Interval, () => _Renderer.sprite = _Sprites[mIndex++ % _Sprites.Length], repeatCount);

            if (!_Loop)
            {
                float delay = _Interval * repeatCount;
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

