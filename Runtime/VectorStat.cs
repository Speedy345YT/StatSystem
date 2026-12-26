using System;
using System.Collections.Generic;
using UnityEngine;
namespace StatSystem
{
    [Serializable]
    public class VectorStat : Stat<Vector3>
    {
        Vector3? minValue;
        Vector3? maxValue;
        public VectorStat(Vector3 baseValue, Vector3? minValue, Vector3? maxValue)
        {
            BaseValue = baseValue;
            isDirty = true;
            this.minValue = minValue;
            this.maxValue = maxValue;
        }

        public override Vector3 Value
        {
            get
            {
                if (!isDirty)
                    return CachedValue;

                Vector3 flatSum = Vector3.zero;
                Vector3 additiveMultSum = Vector3.zero;
                Vector3 multiplicativeMultProduct = Vector3.one;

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
                                multiplicativeMultProduct = Vector3.Scale(multiplicativeMultProduct, mod.value);
                                break;
                        }
                    }
                }

                Vector3 additiveValue = Vector3.Scale(BaseValue + flatSum, Vector3.one + additiveMultSum);
                CachedValue = Vector3.Scale(additiveValue, multiplicativeMultProduct);
                isDirty = false;

                return CachedValue;
            }
        }
        public float x => Value.x;
        public float y => Value.y;
        public float z => Value.z;
        public float Magnitude => Value.magnitude;
        public Vector3 Normalized => Value.normalized;
        public Vector3 ChangePercent => new Vector3(Value.x / BaseValue.x, Value.y / BaseValue.y, Value.z / BaseValue.z);
    }
}