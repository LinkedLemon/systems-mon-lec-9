using UnityEngine;
using Code.Data;

namespace Code.Systems
{
    public class BattleController
    {
        private GameStateManager _gameState;
        private TypeChartData _typeChart;

        public BattleController(GameStateManager gameState, TypeChartData typeChart)
        {
            _gameState = gameState;
            _typeChart = typeChart;
        }

        public bool PlayerGoesFirst()
        {
            if (_gameState.ActivePockyMan.Speed > _gameState.CurrentEnemy.Speed)
                return true;
            if (_gameState.ActivePockyMan.Speed < _gameState.CurrentEnemy.Speed)
                return false;
            return Random.value > 0.5f;
        }

        public int CalculateDamage(RuntimePockyManInstance attacker, RuntimePockyManInstance defender, AttackData attack)
        {
            if (Random.Range(0, 100) >= attack.Accuracy)
            {
                return -1;
            }

            int baseDamage = Mathf.Max(1, attack.BasePower - defender.Defense);
            float typeMultiplier = _typeChart.GetMultiplier(attacker.Type, defender.Type);
            int finalDamage = Mathf.Max(1, Mathf.RoundToInt(baseDamage * typeMultiplier));
            return finalDamage;
        }

        public float GetTypeMultiplier(PockyManType attacker, PockyManType defender)
        {
            return _typeChart.GetMultiplier(attacker, defender);
        }

        public string GetEffectivenessMessage(float multiplier)
        {
            if (multiplier > 1.5f) return "IT'S SUPER EFFECTIVE!";
            if (multiplier < 0.75f) return "IT'S NOT VERY EFFECTIVE...";
            return "";
        }

        public BattleResult CheckBattleEnd()
        {
            if (_gameState.CurrentEnemy.IsFainted)
                return BattleResult.PlayerVictory;
            if (_gameState.ActivePockyMan.IsFainted)
                return BattleResult.PlayerDefeat;
            return BattleResult.Continue;
        }
    }
}
