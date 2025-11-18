using System.Collections.Generic;
using UnityEngine;

namespace Code.Data
{
    [System.Serializable]
    public struct Encounter
    {
        [field: SerializeField] public PockyManData PockyMan { get; set; }
        [field: SerializeField] public int StatModifier { get; set; }
        [field: SerializeField] public string IntroText { get; set; }
        [field: SerializeField] public string ResultText { get; set; }
        [field: SerializeField] public List<ItemData> ItemRewardPool { get; set; }
    }

    [CreateAssetMenu(fileName = "NewEncounterFlow", menuName = "PockyMan/Encounter Flow")]
    public class EncounterFlow : ScriptableObject
    {
        [field: SerializeField] public string FlowName { get; private set; }
        [field: SerializeField] public List<Encounter> Encounters { get; private set; } = new List<Encounter>();

        public int TotalEncounters => Encounters?.Count ?? 0;

        public Encounter GetEncounter(int index)
        {
            if (Encounters == null || index < 0 || index >= Encounters.Count)
            {
                Debug.LogError($"Invalid encounter index: {index}");
                return default;
            }
            return Encounters[index];
        }
    }
}
