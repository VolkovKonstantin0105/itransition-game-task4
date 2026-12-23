namespace FourthTaskItransition.LogicGame
{
    public class Game
    {
        private GameObjects _playerGameObject;
        private GameObjects _machinGameObject;
        private Random _random = new();

        public Game() { }

        public void SetPlayerObject(GameObjects obj) => _playerGameObject = obj;

        public async Task<int> Play()
        {
            _machinGameObject = GetRandomGameObject();

            if (_machinGameObject == _playerGameObject)
                return 0;

            bool playerWins =
                (_playerGameObject == GameObjects.Stone && _machinGameObject == GameObjects.Sheath) ||
                (_playerGameObject == GameObjects.Sheath && _machinGameObject == GameObjects.Paper) ||
                (_playerGameObject == GameObjects.Paper && _machinGameObject == GameObjects.Stone);

            return playerWins ? 1 : -1;
        }

        private GameObjects GetRandomGameObject()
        {
            int value = _random.Next(0, 3);
            return (GameObjects)value;
        }

        public GameObjects GetMachineObject() => _machinGameObject;
    }
}