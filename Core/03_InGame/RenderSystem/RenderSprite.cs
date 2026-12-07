using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PahlUnity
{
    public class RenderSprite : RenderBase
    {
        public override bool IsShow { get => mSpriteRenderer.enabled; set => mSpriteRenderer.enabled = value; }
        public override Color Color { get => mSpriteRenderer.color; set => mSpriteRenderer.color = value; }
        public override float Opacity { get => mSpriteRenderer.color.a; set => mSpriteRenderer.ExSetAlpha(value); }
        public override bool FlipX { get => mSpriteRenderer.flipX; set => mSpriteRenderer.flipX = value; }

        public override float Emission
        {
            get
            {
                return mEmission;
            }
            set
            {
                mEmission = value;
                UpdateEmission();
            }
        }

        SpriteRenderer mSpriteRenderer;
        ShaderController mShaderCtrl;
        float mEmission = 0;

        void Awake()
        {
            mSpriteRenderer = GetComponent<SpriteRenderer>();
            mShaderCtrl = GetComponent<ShaderController>();
        }

        void UpdateEmission()
        {
            mShaderCtrl.SetFloat("_FlashAmount", mEmission);
        }

    }
}