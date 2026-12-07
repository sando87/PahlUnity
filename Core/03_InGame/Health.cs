using System;
using System.Collections;
using System.ComponentModel;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;

namespace PahlUnity
{
    public class Health : MonoBehaviour
    {
        [SerializeField, Foldout("Events")] UnityEvent<IDamageInfo, BaseObject> _OnDamaged;
        [SerializeField, Foldout("Events")] UnityEvent<BaseObject> _OnDied;

        public event Action<HealthInfo, HealthInfo> OnStateChanged;
        public event Action<IDamageInfo, BaseObject> OnDamaged;
        public event Action<BaseObject> OnDied;

        public bool IsDead => mCurrentHP <= 0.01f;

        public float HpRate => mMaxCurrentHP > 0 ? mCurrentHP / mMaxCurrentHP : 1;
        public float ManaRate => mMaxCurrentMana > 0 ? mCurrentMana / mMaxCurrentMana : 1;
        public float ShieldRate => mMaxCurrentShield > 0 ? mCurrentShield / mMaxCurrentShield : 1;

        public int MaxHealth => mMaxCurrentHP;
        public int MaxMana => mMaxCurrentMana;
        public int MaxShield => mMaxCurrentShield;

        public float CurrentHP => mCurrentHP;
        public float CurrentMana => mCurrentMana;
        public float CurrentShield => mCurrentShield;

        protected int mMaxCurrentHP = 10;
        protected int mMaxCurrentMana = 0;
        protected int mMaxCurrentShield = 0;

        [SerializeField, NaughtyAttributes.ReadOnly]
        protected float mCurrentHP = 10;
        [SerializeField, NaughtyAttributes.ReadOnly]
        protected float mCurrentMana = 0;
        [SerializeField, NaughtyAttributes.ReadOnly]
        protected float mCurrentShield = 0;

        protected BaseObject mBaseObj = null;

        public LockCounter LockDamagable = new LockCounter();

        protected virtual void Awake()
        {
            mBaseObj = this.ExGetBase();
        }

        public void SetMaxStats(float maxHP, float maxMana, float maxShield, bool keepRate)
        {
            HealthInfo before = GetCurrentHealthInfo();
            if (keepRate)
            {
                float hpRate = HpRate;
                float manaRate = ManaRate;
                float shieldRate = ShieldRate;

                mMaxCurrentHP = maxHP.ExFloorToInt();
                mMaxCurrentMana = maxMana.ExFloorToInt();
                mMaxCurrentShield = maxShield.ExFloorToInt();

                mCurrentHP = mMaxCurrentHP * hpRate;
                mCurrentMana = mMaxCurrentMana * manaRate;
                mCurrentShield = mMaxCurrentShield * shieldRate;
            }
            else
            {
                mMaxCurrentHP = maxHP.ExFloorToInt();
                mMaxCurrentMana = maxMana.ExFloorToInt();
                mMaxCurrentShield = maxShield.ExFloorToInt();

                mCurrentHP = mMaxCurrentHP;
                mCurrentMana = mMaxCurrentMana;
                mCurrentShield = mMaxCurrentShield;
            }

            HealthInfo after = GetCurrentHealthInfo();
            InvokeStateChanged(before, after);
        }

        public void SetNewHealth(float newHP, float newMana, float newShield)
        {
            if (IsDead) return;

            HealthInfo before = GetCurrentHealthInfo();
            mCurrentHP = newHP;
            mCurrentHP.ExSetMaximum(mMaxCurrentHP);
            mCurrentMana = newMana;
            mCurrentMana.ExSetMaximum(mMaxCurrentMana);
            mCurrentShield = newShield;
            mCurrentShield.ExSetMaximum(mMaxCurrentShield);
            HealthInfo after = GetCurrentHealthInfo();

            InvokeStateChanged(before, after);
        }
        public void GetDamaged(IDamageInfo damage, BaseObject attacker)
        {
            if (IsDead || damage.Value <= 0 || LockDamagable.IsLocked) return;

            HealthInfo before = GetCurrentHealthInfo();
            mCurrentHP -= damage.Value;
            mCurrentHP.ExSetClamp(0, mMaxCurrentHP);
            HealthInfo after = GetCurrentHealthInfo();

            InvokeStateChanged(before, after);
            InvokeDamaged(damage, attacker);

            if (IsDead)
            {
                InvokeDied(attacker);
            }
        }
        public void GetDied()
        {
            if (IsDead) return;

            HealthInfo before = GetCurrentHealthInfo();
            mCurrentHP = 0;
            mCurrentShield = 0;
            mCurrentMana = 0;
            HealthInfo after = GetCurrentHealthInfo();
            InvokeStateChanged(before, after);
            InvokeDied(mBaseObj);
        }
        public void Heal(float amount)
        {
            if (IsDead || amount <= 0) return;
            HealthInfo before = GetCurrentHealthInfo();
            mCurrentHP += amount;
            mCurrentHP.ExSetMaximum(mMaxCurrentHP);
            HealthInfo after = GetCurrentHealthInfo();
            InvokeStateChanged(before, after);
        }
        public void UseMana(float amount)
        {
            HealthInfo before = GetCurrentHealthInfo();
            mCurrentMana -= amount;
            mCurrentMana.ExSetMinimum(0);
            HealthInfo after = GetCurrentHealthInfo();
            InvokeStateChanged(before, after);
        }
        public void RestoreMana(float amount)
        {
            if (IsDead || amount <= 0) return;
            HealthInfo before = GetCurrentHealthInfo();
            mCurrentMana += amount;
            mCurrentMana.ExSetMaximum(mMaxCurrentMana);
            HealthInfo after = GetCurrentHealthInfo();
            InvokeStateChanged(before, after);
        }
        public void RestoreShield(float amount)
        {
            if (IsDead || amount <= 0) return;
            HealthInfo before = GetCurrentHealthInfo();
            mCurrentShield += amount;
            mCurrentShield.ExSetMaximum(mMaxCurrentShield);
            HealthInfo after = GetCurrentHealthInfo();
            InvokeStateChanged(before, after);
        }

        void InvokeStateChanged(HealthInfo before, HealthInfo after)
        {
            OnStateChanged?.Invoke(before, after);
        }
        void InvokeDamaged(IDamageInfo damage, BaseObject attacker)
        {
            _OnDamaged?.Invoke(damage, attacker);
            OnDamaged?.Invoke(damage, attacker);
        }
        void InvokeDied(BaseObject attacker)
        {
            _OnDied?.Invoke(attacker);
            OnDied?.Invoke(attacker);
        }

        public HealthInfo GetCurrentHealthInfo()
        {
            return new HealthInfo(
                mMaxCurrentHP,
                mMaxCurrentMana,
                mMaxCurrentShield,
                mCurrentHP,
                mCurrentMana,
                mCurrentShield);
        }
    }

    public struct HealthInfo
    {
        public int MaxHealth;
        public int MaxMana;
        public int MaxShield;
        public float CurrentHP;
        public float CurrentMana;
        public float CurrentShield;

        public HealthInfo(int maxHealth, int maxMana, int maxShield, float currentHP, float currentMana, float currentShield)
        {
            MaxHealth = maxHealth;
            MaxMana = maxMana;
            MaxShield = maxShield;
            CurrentHP = currentHP;
            CurrentMana = currentMana;
            CurrentShield = currentShield;
        }

        public bool IsEquals(HealthInfo other)
        {
            return MaxHealth == other.MaxHealth &&
                MaxMana == other.MaxMana &&
                MaxShield == other.MaxShield &&
                CurrentHP.ExIsEquals(other.CurrentHP) &&
                CurrentMana.ExIsEquals(other.CurrentMana) &&
                CurrentShield.ExIsEquals(other.CurrentShield);
        }
    }

    public interface IDamageInfo
    {
        public float Value { get; }
    }
}
