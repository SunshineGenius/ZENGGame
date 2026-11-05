namespace ZENGGame.GameSetup
{
    // In-memory menu selection; no duplicate DontDestroyOnLoad object needed.
    public static class GameSessionConfig
    {
        public static DifficultyLevel SelectedDifficulty { get; private set; } = DifficultyLevel.Normal;
        public static MissionMode SelectedMission { get; private set; } = MissionMode.CrystalCollection;
        public static void Select(DifficultyLevel difficulty, MissionMode mission)
        {
            SelectedDifficulty = difficulty;
            SelectedMission = mission;
        }
    }
}
