using Snakeesktp.Core.Enums;

namespace Snakeesktp.Core.Models
{
    public class GameState
    {
        // Размеры игрового поля.
        public int Width { get; }
        public int Height { get; }

        // Две змейки игроков.
        public Snake PlayerOne { get; }
        public Snake PlayerTwo { get; }

        // Текущая еда на поле.
        private readonly List<Food> _foods = new List<Food>();
        public IReadOnlyList<Food> Foods => _foods;

        // Стены на игровом поле.
        private readonly HashSet<Position> _walls = new HashSet<Position>();
        public IReadOnlySet<Position> Walls => _walls;

        // Состояние матча.
        public GameStatus Status { get; internal set; }

        // Номер текущего игрового тика.
        public long TickNumber { get; internal set; }

        public GameState(
            int width,
            int height,
            Snake playerOne,
            Snake playerTwo)
        {
            if (width <= 0 || height <= 0)
                throw new ArgumentException("Размеры поля должны быть положительными.");

            PlayerOne = playerOne ?? throw new ArgumentNullException(nameof(playerOne));
            PlayerTwo = playerTwo ?? throw new ArgumentNullException(nameof(playerTwo));

            Width = width;
            Height = height;

            Status = GameStatus.WaitingForPlayers;
            TickNumber = 0;
        }

        // Проверка нахождения координат внутри поля.
        public bool IsInsideBoard(Position position)
        {
            return position.X >= 0 && position.X < Width &&
                   position.Y >= 0 && position.Y < Height;
        }

        // Добавление еды.
        public void AddFood(Food food)
        {
            if (food == null)
                throw new ArgumentNullException(nameof(food));

            if (!IsInsideBoard(food.Position))
                throw new ArgumentException("Еда находится за пределами поля.");

            _foods.Add(food);
        }

        // Удаление еды по координатам.
        public void RemoveFoodAt(Position position)
        {
            _foods.RemoveAll(food => food.Position == position);
        }

        // Добавление стены.
        public void AddWall(Position position)
        {
            if (!IsInsideBoard(position))
                throw new ArgumentException("Стена находится за пределами поля.");

            _walls.Add(position);
        }

        // Удаление стены.
        public void RemoveWall(Position position)
        {
            _walls.Remove(position);
        }
    }
}
