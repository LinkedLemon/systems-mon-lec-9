using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Core.Patterns;
using Code.Data;

namespace Code.Systems
{
    public class GameStateManager : Singleton<GameStateManager>
    {
        [field: SerializeField] public EncounterFlow CurrentFlow { get; private set; }

        public Dictionary<string, PockyManData> AllPockyMon { get; private set; }
        public List<ItemData> AllItems { get; private set; }
        public TypeChartData TypeChart { get; private set; }

        public RuntimePockyManInstance ActivePockyMan { get; private set; }
        public RuntimePockyManInstance CurrentEnemy { get; private set; }
        public int CurrentEncounterIndex { get; private set; }
        public GameState CurrentState { get; private set; }
        public string CurrentEncounterIntro { get; private set; }
        public string CurrentEncounterResult { get; private set; }
        public List<ItemData> CurrentEncounterItemPool { get; private set; }

        private bool _isInitialized;

        public void Initialize(EncounterFlow flow)
        {
            if (_isInitialized)
            {
                Debug.LogWarning("GameStateManager already initialized");
                return;
            }

            CurrentFlow = flow;

            AllPockyMon = new Dictionary<string, PockyManData>();
            PockyManData[] pockyMonAssets = Resources.LoadAll<PockyManData>("PockyMon");
            foreach (var pockyMon in pockyMonAssets)
            {
                AllPockyMon[pockyMon.PockyManName.ToUpper()] = pockyMon;
            }

            AllItems = Resources.LoadAll<ItemData>("Items").ToList();
            TypeChart = Resources.Load<TypeChartData>("TypeChart");

            _isInitialized = true;
            CurrentState = GameState.MainMenu;
            CurrentEncounterIndex = -1;

            Debug.Log($"Loaded {AllPockyMon.Count} PockyMon, {AllItems.Count} Items");
        }

        public void SetActivePockyMan(PockyManData pockyManData)
        {
            ActivePockyMan = new RuntimePockyManInstance(pockyManData);
        }

        public List<PockyManData> GetPlayerPockyManOptions()
        {
            return AllPockyMon.Values.Where(p => p.IsPlayerOption).ToList();
        }

        public void StartNewEncounter()
        {
            CurrentEncounterIndex++;

            if (CurrentEncounterIndex >= CurrentFlow.TotalEncounters)
            {
                CurrentState = GameState.Victory;
                return;
            }

            Encounter encounter = CurrentFlow.GetEncounter(CurrentEncounterIndex);

            if (encounter.PockyMan == null)
            {
                Debug.LogError($"Encounter {CurrentEncounterIndex} has no PockyMan assigned!");
                return;
            }

            CurrentEnemy = encounter.StatModifier > 0
                ? new RuntimePockyManInstance(encounter.PockyMan, encounter.StatModifier)
                : new RuntimePockyManInstance(encounter.PockyMan);

            CurrentEncounterIntro = string.IsNullOrEmpty(encounter.IntroText)
                ? $"You will fight {encounter.PockyMan.PockyManName}!"
                : encounter.IntroText;

            CurrentEncounterResult = string.IsNullOrEmpty(encounter.ResultText)
                ? $"You defeated {encounter.PockyMan.PockyManName}!"
                : encounter.ResultText;

            CurrentEncounterItemPool = encounter.ItemRewardPool;

            CurrentState = GameState.PreBattle;
        }

        public void SetState(GameState newState)
        {
            CurrentState = newState;
        }

        public bool IsGameComplete()
        {
            return CurrentEncounterIndex >= CurrentFlow.TotalEncounters - 1;
        }

        public void ResetGame()
        {
            CurrentEncounterIndex = -1;
            ActivePockyMan = null;
            CurrentEnemy = null;
            CurrentState = GameState.MainMenu;
        }
    }
}
