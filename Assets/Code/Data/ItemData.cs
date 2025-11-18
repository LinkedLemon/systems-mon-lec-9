using UnityEngine;

namespace Code.Data
{
    [CreateAssetMenu(fileName = "NewItem", menuName = "PockyMan/Item Data")]
    public class ItemData : ScriptableObject
    {
        [field: SerializeField] public int ItemID { get; set; }
        [field: SerializeField] public string ItemName { get; set; }
        [field: SerializeField] public EffectType EffectType { get; set; }
        [field: SerializeField] public int EffectValue { get; set; }
        [field: SerializeField] public string Description { get; set; }

        public void ApplyTo(RuntimePockyManInstance pockyMan)
        {
            switch (EffectType)
            {
                case EffectType.HealHP:
                    pockyMan.Heal(EffectValue);
                    break;

                case EffectType.BoostDefense:
                    pockyMan.Defense += EffectValue;
                    break;

                case EffectType.BoostSpeed:
                    pockyMan.Speed += EffectValue;
                    break;

                case EffectType.BoostMaxHP:
                    pockyMan.IncreaseMaxHP(EffectValue);
                    break;

                case EffectType.BoostAll:
                    pockyMan.Defense += EffectValue;
                    pockyMan.Speed += EffectValue;
                    break;
            }
        }
    }
}
