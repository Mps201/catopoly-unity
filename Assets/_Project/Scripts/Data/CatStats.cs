namespace Catopoly.Data
{
    public class CatStats
    {
        public float ProductionSpeed { get; set; } = 1f;
        public float MovementSpeed { get; set; } = 3f;
        public int Stamina { get; set; } = 100;
        public int Intelligence { get; set; } = 1;
        public float Markup { get; set; } = 0f;

        public CatStats() { }

        public CatStats(float productionSpeed, float movementSpeed, int stamina, int intelligence, float markup)
        {
            ProductionSpeed = productionSpeed;
            MovementSpeed = movementSpeed;
            Stamina = stamina;
            Intelligence = intelligence;
            Markup = markup;
        }
    }
}