namespace FourthTaskItransition.LogicGame
{
    public class Game
    {
        private string _playerGameObject = "";
        private string _machinGameObject = "";
        private Random _random = new();
        private List<string> _gameObjects;
        private byte[] _secret = new byte[32];

        public Game(List<string> objects)
        {
            _gameObjects = objects;
        }

        public List<string> GetObjects() => _gameObjects;

        public void SetPlayerObject(string obj) => _playerGameObject = obj;

        public void SetObjects(List<string> objects) => _gameObjects = objects;

        public async Task<int> Play()
        {
            _machinGameObject = GetRandomGameObject();

            if (_machinGameObject == _playerGameObject)
                return 0;

            int p = _gameObjects.IndexOf(_playerGameObject);
            int m = _gameObjects.IndexOf(_machinGameObject);
            int n = _gameObjects.Count;
            int d = (m - p + n) % n;

            if (d <= n / 2)
                return 1;
            return -1;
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

        public void MoveUp(int index)
        {
            if (index <= 0) 
                return;
            var tmp = _gameObjects[index - 1];
            _gameObjects[index - 1] = _gameObjects[index];
            _gameObjects[index] = tmp;
        }

        public void MoveDown(int index)
        {
            if (index >= _gameObjects.Count - 1) 
                return;
            var tmp = _gameObjects[index + 1];
            _gameObjects[index + 1] = _gameObjects[index];
            _gameObjects[index] = tmp;
        }

        public void RemoveAt(int index)
        {
            if (_gameObjects.Count <= 3) 
                return;
            _gameObjects.RemoveAt(index);
        }

        public void AddObject(string name)
        {
            _gameObjects.Add(name);
        }
    }
}