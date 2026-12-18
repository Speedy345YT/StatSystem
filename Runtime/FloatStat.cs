using System;
using System.Collections.Generic;
using UnityEngine;

namespace StatSystem
{
    [Serializable]
    public class FloatStat : Stat<float>
    {
        public FloatStat(float baseValue)
        {
            BaseValue = baseValue;
            isDirty = true;
        }

        public override float Value
        {
            get
            {
                if (!isDirty)
                    return CachedValue;

                float flatSum = 0;
                float additiveMultSum = 0;
                float multiplicativeMultProduct = 1f;

                if (modifiers != null && modifiers.Count != 0)
                {
                    foreach (var mod in modifiers)
                    {
                        switch (mod.type)
                        {
                            case StatModifierType.Flat:
                                flatSum += mod.value;
                                break;

                            case StatModifierType.AdditiveMultiplier:
                                additiveMultSum += mod.value;
                                break;

                            case StatModifierType.MultiplicativeMultiplier:
                                multiplicativeMultProduct *= mod.value;
                                break;

                        }
                    }
                }

                CachedValue = (BaseValue + flatSum) * (1f + additiveMultSum) * multiplicativeMultProduct;
                isDirty = false;

                return CachedValue;
            }
        }
        public int FloorValue => Mathf.FloorToInt(Value);
        public int RoundValue => Mathf.RoundToInt(Value);
        public int CeilValue => Mathf.CeilToInt(Value);
        public float ChangeValue => Value / BaseValue;
        public float ChangePercent => Value / BaseValue * 100;
    }
}