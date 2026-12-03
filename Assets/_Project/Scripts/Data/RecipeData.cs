using Catopoly.Data.Enums;

namespace Catopoly.Data
{
    public class RecipeData
    {
        public ResourceType Input { get; }
        public ResourceType Output { get; }
        public float ProductionTime { get; }

        public RecipeData(ResourceType input, ResourceType output, float productionTime)
        {
            Input = input;
            Output = output;
            ProductionTime = productionTime;
        }
    }
}