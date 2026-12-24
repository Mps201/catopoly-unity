using System;
using Catopoly.Data.Enums;

namespace Catopoly.Core
{
    /// <summary>
    /// Хранилище ресурсов: чтение количества и уведомление об изменениях.
    /// </summary>
    public interface IResourceStorage
    {
        event Action<ResourceType, int> CountChanged;

        int GetCount(ResourceType type);
    }

    /// <summary>
    /// Контроллер строительного режима.
    /// </summary>
    public interface IBuildController
    {
        event Action<BuildMode> ModeChanged;

        BuildMode CurrentMode { get; }

        void SetMode(BuildMode mode);
    }

    /// <summary>
    /// Агент-кот: текущее действие, продукт, состояние и прогресс работы.
    /// </summary>
    public interface ICatAgent
    {
        string Name { get; }
        CatAction CurrentAction { get; }
        ResourceType CurrentProduct { get; }
        CatWorkerState CurrentState { get; }

        event Action<CatWorkerState> StateChanged;
        event Action<float> ProgressChanged;

        void SetAction(CatAction action);
        void SetProduct(ResourceType product);
        void SetInputResource(ResourceType input);
        void SetSourceCell(int x, int y);
        void SetDestinationCell(int x, int y);
    }
}