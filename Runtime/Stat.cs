using System;
using System.Collections.Generic;

namespace StatSystem
{
    public class Stat { }
    public abstract class Stat<T> : Stat
    {
        public virtual void AddModifier(string id, T value, StatModifierType type)
        {
            modifiers ??= new List<StatModifier<T>>(4);

            if (modifiers.FindIndex(m => m.id == id) == -1)
            {
                modifiers.Add(new StatModifier<T>(id, value, type));
                isDirty = true;
            }
            else
            {
                UpdateModifier(id, value);
            }
        }
        public virtual void RegisterAddend(string id, T value) => AddModifier(id, value, StatModifierType.Flat);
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
        public virtual void UpdateModifier(string id, T value)
        {
            if (modifiers == null) return;

            int index = modifiers.FindIndex(m => m.id == id);

            if (index != -1)
            {
                var modifier = modifiers[index];

                if (EqualityComparer<T>.Default.Equals(modifier.value, value))
                    return;

                modifier.value = value;
                modifiers[index] = modifier;

                isDirty = true;
            }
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
