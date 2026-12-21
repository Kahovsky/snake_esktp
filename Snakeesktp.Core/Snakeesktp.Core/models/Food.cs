using Snakeesktp.Core.Enums;

namespace Snakeesktp.Core.Models
{
    public class Food
    {
        public Position Position { get; }
        public FoodType Type { get; }

        public Food(Position position, FoodType type)
        {
            Position = position;
            Type = type;
        }
    }
}
