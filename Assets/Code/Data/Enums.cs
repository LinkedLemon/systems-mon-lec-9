namespace Code.Data
{
    public enum PockyManType
    {
        Normal,
        Fire,
        Water,
        Grass,
        Electric,
        Flying,
        Rock
    }

    public enum EffectType
    {
        HealHP,
        BoostAttack,
        BoostDefense,
        BoostSpeed,
        BoostMaxHP,
        BoostAll
    }

    public enum GameState
    {
        MainMenu,
        SelectingPockyMan,
        PreBattle,
        PlayerTurn,
        EnemyTurn,
        SelectingReward,
        GameOver,
        Victory
    }

    public enum BattleResult
    {
        Continue,
        PlayerVictory,
        PlayerDefeat
    }
}
