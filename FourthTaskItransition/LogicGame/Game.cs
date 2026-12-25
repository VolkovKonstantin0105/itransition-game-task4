namespace FourthTaskItransition.LogicGame
{
    public class Game
    {
        private string _playerGameObject;
        private string _machinGameObject;
        private Random _random = new();
        private List<string> _gameObjects;

        public Game(List<string> objects)
        {
            _gameObjects = objects;
        }

        public void SetPlayerObject(string obj) => _playerGameObject = obj;

        public async Task<int> Play()
        {
            _machinGameObject = GetRandomGameObject();

            if (_machinGameObject == _playerGameObject)
                return 0;

            bool playerWins =
                (_playerGameObject == "stone" && _machinGameObject == "sheath") ||
                (_playerGameObject == "sheath" && _machinGameObject == "paper") ||
                (_playerGameObject == "paper" && _machinGameObject == "stone");

            return playerWins ? 1 : -1;
        }

        private string GetRandomGameObject()
        {
            int value = _random.Next(0, _gameObjects.Count);
            return _gameObjects[value];
        }

        public string GetMachineObject() => _machinGameObject;

        public List<string> AddNewGameObjects()
        {

            return _gameObjects;
        }
    }
}