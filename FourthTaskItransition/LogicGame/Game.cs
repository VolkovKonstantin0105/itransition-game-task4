namespace FourthTaskItransition.LogicGame
{
    public class Game
    {
        private const int START_RESULT_VALUE = -1;
        private GameObjects _playerGameObject;
        private Random _random = new Random();
        private int _resultGame;
        public Game(GameObjects gameObject) 
        {
            _playerGameObject = gameObject; 
        }

        public async Task<int> Play(HttpContext context)
        {
            int result = START_RESULT_VALUE;
            var gameObject = GetRandomGameObject();

            if (gameObject == _playerGameObject)
                return 0;
            if ((_playerGameObject == GameObjects.Stone && gameObject == GameObjects.Sheath)
                || (_playerGameObject == GameObjects.Sheath && gameObject == GameObjects.Paper)
                || (_playerGameObject == GameObjects.Paper && gameObject == GameObjects.Sheath))
                return 1;

            return result;
        }

        private GameObjects GetRandomGameObject()
        {
            int value = _random.Next(0, 3);
            GameObjects gameObject = (GameObjects)value;
            return gameObject;
        }

        public int GetResultGame() => _resultGame;
    }
}
