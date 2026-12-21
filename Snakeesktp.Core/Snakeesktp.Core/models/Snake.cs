using Snakeesktp.Core.Enums;

namespace Snakeesktp.Core.Models
{
    public class Snake
    {
        // Сегменты тела. Первый элемент — голова.
        private readonly List<Position> _body;

        // Текущее направление движения.
        public Direction Direction { get; private set; }

        // Доступ к сегментам змейки.
        public IReadOnlyList<Position> Body => _body;

        // Положение головы.
        public Position Head => _body[0];

        // Длина змейки.
        public int Length => _body.Count;

        public Snake(List<Position> initialBody, Direction direction)
        {
            if (initialBody == null || initialBody.Count == 0)
                throw new ArgumentException("Змейка должна иметь хотя бы один сегмент.");

            _body = new List<Position>(initialBody);
            Direction = direction;
        }

        // Изменение направления движения.
        public void ChangeDirection(Direction newDirection)
        {
            if (IsOpposite(Direction, newDirection))
                return;

            Direction = newDirection;
        }

        // Движение на одну клетку.
        public void Move(bool grow = false)
        {
            Position newHead = Direction switch
            {
                Direction.Up => new Position(Head.X, Head.Y - 1),
                Direction.Down => new Position(Head.X, Head.Y + 1),
                Direction.Left => new Position(Head.X - 1, Head.Y),
                Direction.Right => new Position(Head.X + 1, Head.Y),
                _ => throw new InvalidOperationException("Неизвестное направление.")
            };

            _body.Insert(0, newHead);

            if (!grow)
                _body.RemoveAt(_body.Count - 1);
        }

        private static bool IsOpposite(Direction first, Direction second)
        {
            return (first == Direction.Up && second == Direction.Down) ||
                   (first == Direction.Down && second == Direction.Up) ||
                   (first == Direction.Left && second == Direction.Right) ||
                   (first == Direction.Right && second == Direction.Left);
        }
    }
}
