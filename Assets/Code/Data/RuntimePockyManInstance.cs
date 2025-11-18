using UnityEngine;

namespace Code.Data
{
    public class RuntimePockyManInstance
    {
        public PockyManData BaseData { get; private set; }
        public int CurrentHP { get; set; }
        public int Defense { get; set; }
        public int Speed { get; set; }

        public string PockyManName => BaseData.PockyManName;
        public int MaxHP => BaseData.MaxHP;
        public PockyManType Type => BaseData.Type;
        public bool IsPlayerOption => BaseData.IsPlayerOption;
        public bool IsFainted => CurrentHP <= 0;

        public RuntimePockyManInstance(PockyManData baseData)
        {
            BaseData = baseData;
            CurrentHP = baseData.MaxHP;
            Defense = baseData.Defense;
            Speed = baseData.Speed;
        }

        public RuntimePockyManInstance(PockyManData baseData, int statModifier)
        {
            BaseData = baseData;
            CurrentHP = baseData.MaxHP + statModifier;
            Defense = baseData.Defense + statModifier;
            Speed = baseData.Speed + statModifier;
        }

        public int TakeDamage(int damage)
        {
            int actualDamage = Mathf.Min(damage, CurrentHP);
            CurrentHP = Mathf.Max(0, CurrentHP - damage);
            return actualDamage;
        }

        public void Heal(int amount)
        {
            CurrentHP = Mathf.Min(MaxHP, CurrentHP + amount);
        }

        public void IncreaseMaxHP(int amount)
        {
            int oldMax = MaxHP;
            BaseData.MaxHP += amount;
            CurrentHP += amount;
        }
    }
}
