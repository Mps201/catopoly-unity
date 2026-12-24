using Catopoly.Data.Enums;

namespace Catopoly.Data
{
    public static class CatRecipes
    {
        public static ResourceType GetInputFor(ResourceType product)
        {
            switch (product)
            {
                case ResourceType.Fabric: return ResourceType.Wool;
                case ResourceType.Scarf: return ResourceType.Fabric;
                case ResourceType.Gloves: return ResourceType.Fabric;
                default: return ResourceType.None;
            }
        }
    }
}