using System.Collections.Generic;
using UnityEngine;

namespace Code.Data
{
    [CreateAssetMenu(fileName = "TypeChart", menuName = "PockyMan/Type Chart")]
    public class TypeChartData : ScriptableObject
    {
        public Dictionary<PockyManType, Dictionary<PockyManType, float>> Multipliers { get; set; }

        private void OnEnable()
        {
            if (Multipliers == null)
            {
                Multipliers = new Dictionary<PockyManType, Dictionary<PockyManType, float>>();
            }
        }

        public void SetMultiplier(PockyManType attacker, PockyManType defender, float multiplier)
        {
            if (!Multipliers.ContainsKey(attacker))
            {
                Multipliers[attacker] = new Dictionary<PockyManType, float>();
            }
            Multipliers[attacker][defender] = multiplier;
        }

        public float GetMultiplier(PockyManType attacker, PockyManType defender)
        {
            if (Multipliers.TryGetValue(attacker, out var defenderDict))
            {
                if (defenderDict.TryGetValue(defender, out var multiplier))
                {
                    return multiplier;
                }
            }
            return 1.0f;
        }
    }
}
