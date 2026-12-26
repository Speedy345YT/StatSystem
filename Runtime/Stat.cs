using System;
using System.Collections.Generic;

namespace StatSystem
{
    public abstract class Stat<T>
    {
        public virtual void AddModifier(string id, T value, StatModifierType type)
        {
            modifiers ??= new List<StatModifier<T>>();

            if (modifiers.FindIndex(m => m.id == id) == -1)
            {
                var mod = new StatModifier<T>(id, value, type);
                modifiers.Add(mod);
                isDirty = true;
                return;
            }
            return;
        }
        public virtual void RegisterAddend(string id, T value) => AddModifier(id, value, StatModifierType.Flat);
        public virtual void RegisterAdditiveMultiplier(string id, T value) => AddModifier(id, value, StatModifierType.AdditiveMultiplier);
        public virtual void RegisterMultiplier(string id, T value) => AddModifier(id, value, StatModifierType.MultiplicativeMultiplier);

        public virtual void RemoveModifier(string id)
        {
            if (modifiers == null) return;
            int index = modifiers.FindIndex(m => m.id == id);

            if (index != -1)
            {
                modifiers.RemoveAt(index);
                isDirty = true;
            }
        }
        public virtual void UpdateModifier(string id, T value, StatModifierType? type = null)
        {
            if (modifiers == null) return;

            int index = modifiers.FindIndex(m => m.id == id);
            if (index == -1) return;

            var modifier = modifiers[index];

            if (EqualityComparer<T>.Default.Equals(modifier.value, value))
                return;

            if (type != null) modifier.type = type.Value;
            modifier.value = value;
            modifiers[index] = modifier;

            isDirty = true;
            return;
        }
        public abstract T Value { get; }
        public T BaseValue;
        public T CachedValue;
        protected bool isDirty {
            get {  return _isDirty; }
            set
            {
                _isDirty = value;
                if (_isDirty) OnValueModified?.Invoke();
            }
        }
        private bool _isDirty;
        public List<StatModifier<T>> modifiers;
        public Action OnValueModified;
        public static implicit operator T(Stat<T> var) => var.Value;
    }
    [Serializable]
    public struct StatModifier<T>
    {
        public string id;
        public T value;
        public StatModifierType type;

        public StatModifier(string id, T value, StatModifierType type)
        {
            this.id = id;
            this.value = value;
            this.type = type;
        }
    }
    public enum StatModifierType
    {
        Flat, //+5
        AdditiveMultiplier, //+20%
        MultiplicativeMultiplier, //*2
    }
}
