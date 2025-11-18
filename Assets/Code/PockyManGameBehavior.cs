using System.Collections.Generic;
using UnityEngine;
using Commodore;
using Code.Data;
using Code.Systems;

namespace Code
{
    public class PockyManGameBehavior : CommodoreBehavior
    {
        [field: SerializeField] public EncounterFlow StartingFlow { get; private set; }

        private GameStateManager _gameState;
        private BattleController _battleController;
        private RewardController _rewardController;
        private List<ItemData> _currentRewards;

        private void Start()
        {
            _gameState = GameStateManager.Instance;
            _gameState.Initialize(StartingFlow);

            _battleController = new BattleController(_gameState, _gameState.TypeChart);
            _rewardController = new RewardController(_gameState.AllItems);

            if (GameStats.Instance != null)
            {
                GameStats.Instance.SetLeftStat($"ENCOUNTER 0/{StartingFlow.TotalEncounters}");
                GameStats.Instance.SetCenterStat("NO ENEMY");
                GameStats.Instance.SetRightStat("HEALTH: --/--");
            }
        }

        protected override string ProcessCommand(string command)
        {
            command = command.ToUpper().Trim();

            switch (_gameState.CurrentState)
            {
                case GameState.MainMenu:
                    return HandleMainMenu(command);

                case GameState.SelectingPockyMan:
                    return HandlePockyManSelection(command);

                case GameState.PreBattle:
                    return HandlePreBattle(command);

                case GameState.PlayerTurn:
                    return HandlePlayerTurn(command);

                case GameState.SelectingReward:
                    return HandleRewardSelection(command);

                case GameState.Victory:
                    return "CONGRATULATIONS! YOU DEFEATED ALL ENCOUNTERS!\nTYPE 'RESTART' TO PLAY AGAIN";

                case GameState.GameOver:
                    return "GAME OVER!\nTYPE 'RESTART' TO TRY AGAIN";

                default:
                    return "UNKNOWN STATE";
            }
        }

        private string HandleMainMenu(string command)
        {
            if (command == "START")
            {
                var options = _gameState.GetPlayerPockyManOptions();
                string response = "SELECT YOUR POCKYMAN:\n";
                foreach (var pockyMan in options)
                {
                    response += $"- {pockyMan.PockyManName.ToUpper()}\n";
                }
                response += "\nTYPE THE POCKYMAN NAME TO SELECT";
                _gameState.SetState(GameState.SelectingPockyMan);
                return response;
            }

            return "POCKYMAN BATTLE SYSTEM\n\nTYPE 'START' TO BEGIN";
        }

        private string HandlePockyManSelection(string command)
        {
            if (_gameState.AllPockyMon.TryGetValue(command.ToUpper(), out PockyManData selectedPockyMan))
            {
                if (selectedPockyMan.IsPlayerOption)
                {
                    _gameState.SetActivePockyMan(selectedPockyMan);
                    _gameState.StartNewEncounter();
                    UpdateGameStats();
                    return $"YOU SELECTED {selectedPockyMan.PockyManName.ToUpper()}!\n\n{GetBattleStartMessage()}";
                }
            }

            return $"INVALID POCKYMAN: {command}\nTRY AGAIN";
        }

        private string HandlePreBattle(string command)
        {
            if (command == "FIGHT" || command == "BATTLE" || command == "START")
            {
                _gameState.SetState(GameState.PlayerTurn);
                AttackData atk1 = _gameState.ActivePockyMan.BaseData.Attack1;
                AttackData atk2 = _gameState.ActivePockyMan.BaseData.Attack2;
                return "BATTLE START!\n\n" +
                       $"TYPE '1' FOR {atk1.AttackName.ToUpper()} (POW:{atk1.BasePower} ACC:{atk1.Accuracy}%)\n" +
                       $"TYPE '2' FOR {atk2.AttackName.ToUpper()} (POW:{atk2.BasePower} ACC:{atk2.Accuracy}%)\n" +
                       "TYPE 'STATS' TO VIEW INFO";
            }

            if (command == "STATS")
            {
                return GetStatsDisplay();
            }

            return "TYPE 'FIGHT' TO START THE BATTLE\nTYPE 'STATS' TO VIEW POCKYMAN INFO";
        }

        private string HandlePlayerTurn(string command)
        {
            if (command == "1" || command == "2")
            {
                int attackChoice = int.Parse(command);
                return ExecutePlayerAttack(attackChoice);
            }

            if (command == "STATS")
            {
                return GetStatsDisplay();
            }

            AttackData atk1 = _gameState.ActivePockyMan.BaseData.Attack1;
            AttackData atk2 = _gameState.ActivePockyMan.BaseData.Attack2;
            return $"TYPE '1' FOR {atk1.AttackName.ToUpper()} (POW:{atk1.BasePower} ACC:{atk1.Accuracy}%)\n" +
                   $"TYPE '2' FOR {atk2.AttackName.ToUpper()} (POW:{atk2.BasePower} ACC:{atk2.Accuracy}%)\n" +
                   "TYPE 'STATS' TO VIEW INFO";
        }

        private string ExecutePlayerAttack(int attackChoice)
        {
            string result = "";
            AttackData playerAttack = attackChoice == 1 ? _gameState.ActivePockyMan.BaseData.Attack1 : _gameState.ActivePockyMan.BaseData.Attack2;
            AttackData enemyAttack = Random.value > 0.5f ? _gameState.CurrentEnemy.BaseData.Attack1 : _gameState.CurrentEnemy.BaseData.Attack2;

            bool playerFirst = _battleController.PlayerGoesFirst();

            if (playerFirst)
            {
                result += ExecuteAttack(_gameState.ActivePockyMan, _gameState.CurrentEnemy, playerAttack, true);
                UpdateGameStats();

                BattleResult battleResult = _battleController.CheckBattleEnd();
                if (battleResult == BattleResult.PlayerVictory)
                {
                    return result + HandleVictory();
                }

                result += "\n" + ExecuteAttack(_gameState.CurrentEnemy, _gameState.ActivePockyMan, enemyAttack, false);
                UpdateGameStats();

                battleResult = _battleController.CheckBattleEnd();
                if (battleResult == BattleResult.PlayerDefeat)
                {
                    _gameState.SetState(GameState.GameOver);
                    return result + "\n\nYOUR POCKYMAN FAINTED!\nGAME OVER";
                }
            }
            else
            {
                result += ExecuteAttack(_gameState.CurrentEnemy, _gameState.ActivePockyMan, enemyAttack, false);
                UpdateGameStats();

                BattleResult battleResult = _battleController.CheckBattleEnd();
                if (battleResult == BattleResult.PlayerDefeat)
                {
                    _gameState.SetState(GameState.GameOver);
                    return result + "\n\nYOUR POCKYMAN FAINTED!\nGAME OVER";
                }

                result += "\n" + ExecuteAttack(_gameState.ActivePockyMan, _gameState.CurrentEnemy, playerAttack, true);
                UpdateGameStats();

                battleResult = _battleController.CheckBattleEnd();
                if (battleResult == BattleResult.PlayerVictory)
                {
                    return result + HandleVictory();
                }
            }

            AttackData atk1 = _gameState.ActivePockyMan.BaseData.Attack1;
            AttackData atk2 = _gameState.ActivePockyMan.BaseData.Attack2;
            return result + $"\n\nTYPE '1' FOR {atk1.AttackName.ToUpper()} OR '2' FOR {atk2.AttackName.ToUpper()}";
        }

        private string ExecuteAttack(RuntimePockyManInstance attacker, RuntimePockyManInstance defender, AttackData attack, bool isPlayer)
        {
            int damage = _battleController.CalculateDamage(attacker, defender, attack);

            string attackerName = isPlayer ? "YOU" : attacker.PockyManName.ToUpper();
            string result = $"{attackerName} USE {attack.AttackName.ToUpper()}!\n";

            if (damage == -1)
            {
                result += "THE ATTACK MISSED!";
                return result;
            }

            float multiplier = _battleController.GetTypeMultiplier(attacker.Type, defender.Type);
            defender.TakeDamage(damage);

            string effectiveness = _battleController.GetEffectivenessMessage(multiplier);
            if (!string.IsNullOrEmpty(effectiveness))
            {
                result += effectiveness + "\n";
            }

            string defenderName = isPlayer ? defender.PockyManName.ToUpper() : "YOU";
            result += $"{defenderName} TAKE {damage} DAMAGE!";

            return result;
        }

        private string HandleVictory()
        {
            _currentRewards = _rewardController.SelectRandomRewards(2, _gameState.CurrentEncounterItemPool);
            _gameState.SetState(GameState.SelectingReward);

            return "\n\n" + _gameState.CurrentEncounterResult.ToUpper() + "\n\n" + _rewardController.GetRewardPrompt(_currentRewards);
        }

        private string HandleRewardSelection(string command)
        {
            if (int.TryParse(command, out int choice) && choice >= 1 && choice <= _currentRewards.Count)
            {
                ItemData selectedItem = _currentRewards[choice - 1];
                _rewardController.ApplyItemEffect(selectedItem, _gameState.ActivePockyMan);

                string result = $"YOU RECEIVED {selectedItem.ItemName.ToUpper()}!\n{selectedItem.Description.ToUpper()}";

                if (_gameState.IsGameComplete())
                {
                    _gameState.SetState(GameState.Victory);
                    return result + "\n\nALL ENCOUNTERS COMPLETE!\nYOU WIN!";
                }

                _gameState.StartNewEncounter();
                UpdateGameStats();
                return result + "\n\n" + GetBattleStartMessage();
            }

            return "INVALID CHOICE. SELECT 1 OR 2";
        }

        private string GetBattleStartMessage()
        {
            return $"{_gameState.CurrentEncounterIntro}\n\n" +
                   $"{_gameState.CurrentEnemy.PockyManName}\n" +
                   $"HP: {_gameState.CurrentEnemy.CurrentHP}/{_gameState.CurrentEnemy.MaxHP}\n" +
                   $"TYPE: {_gameState.CurrentEnemy.Type}\n\n" +
                   "TYPE 'FIGHT' TO START";
        }

        private string GetStatsDisplay()
        {
            string stats = $"YOUR {_gameState.ActivePockyMan.PockyManName}:\n";
            stats += $"HP: {_gameState.ActivePockyMan.CurrentHP}/{_gameState.ActivePockyMan.MaxHP}\n";
            stats += $"DEFENSE: {_gameState.ActivePockyMan.Defense}\n";
            stats += $"SPEED: {_gameState.ActivePockyMan.Speed}\n";
            stats += $"TYPE: {_gameState.ActivePockyMan.Type}\n\n";

            stats += $"ENEMY {_gameState.CurrentEnemy.PockyManName}:\n";
            stats += $"HP: {_gameState.CurrentEnemy.CurrentHP}/{_gameState.CurrentEnemy.MaxHP}\n";
            stats += $"TYPE: {_gameState.CurrentEnemy.Type}";

            return stats;
        }

        private void UpdateGameStats()
        {
            if (GameStats.Instance == null) return;

            if (_gameState.CurrentEncounterIndex >= 0)
            {
                GameStats.Instance.SetLeftStat($"ENCOUNTER {_gameState.CurrentEncounterIndex + 1}/{StartingFlow.TotalEncounters}");
            }

            if (_gameState.CurrentEnemy != null)
            {
                GameStats.Instance.SetCenterStat($"{_gameState.CurrentEnemy.PockyManName.ToUpper()} {_gameState.CurrentEnemy.CurrentHP}/{_gameState.CurrentEnemy.MaxHP}");
            }

            if (_gameState.ActivePockyMan != null)
            {
                GameStats.Instance.SetRightStat($"HEALTH: {_gameState.ActivePockyMan.CurrentHP}/{_gameState.ActivePockyMan.MaxHP}");
            }
        }
    }
}
