using UnityEngine;

namespace Code.Data
{
    [System.Serializable]
    public class AttackData
    {
        [field: SerializeField] public string AttackName { get; set; }
        [field: SerializeField] public int BasePower { get; set; }
        [field: SerializeField] public int Accuracy { get; set; }
    }

    [CreateAssetMenu(fileName = "NewPockyMan", menuName = "PockyMan/PockyMan Data")]
    public class PockyManData : ScriptableObject
    {
        [field: SerializeField] public string PockyManName { get; set; }
        [field: SerializeField] public int MaxHP { get; set; }
        [field: SerializeField] public int CurrentHP { get; set; }
        [field: SerializeField] public int Defense { get; set; }
        [field: SerializeField] public int Speed { get; set; }
        [field: SerializeField] public PockyManType Type { get; set; }
        [field: SerializeField] public bool IsPlayerOption { get; set; }
        [field: SerializeField] public string Description { get; set; }
        [field: SerializeField] public AttackData Attack1 { get; set; }
        [field: SerializeField] public AttackData Attack2 { get; set; }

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
            MaxHP += amount;
            CurrentHP += amount;
        }

        public bool IsFainted => CurrentHP <= 0;
    }
}
