using System.Collections;
using System.Collections.Generic;
using System.IO;
using Catopoly.Data;
using Catopoly.Data.Enums;
using Catopoly.Data.Save;
using UnityEngine;

namespace Catopoly.Components
{
    public class SaveManager : MonoBehaviour
    {
        public static SaveManager Instance { get; private set; }

        private string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            if (File.Exists(SavePath))
                StartCoroutine(LoadAfterScene());
        }

        private IEnumerator LoadAfterScene()
        {
            yield return new WaitForEndOfFrame();
            Load();
        }

        private void OnApplicationQuit() => Save();

        public void Save()
        {
            var save = new SaveGame();

            foreach (var kv in GridManager.Instance.Conveyors)
            {
                save.objects.Add(new SavedObject
                {
                    kind = SavedObjectKind.Conveyor,
                    x = kv.Key.x,
                    y = kv.Key.y,
                    direction = (int)kv.Value.Data.Direction,
                    resources = Collect(kv.Value.Data.Resources)
                });
            }

            foreach (var kv in GridManager.Instance.Machines)
            {
                var obj = new SavedObject { kind = SavedObjectKind.Machine, x = kv.Key.x, y = kv.Key.y };
                if (kv.Value.Data.IsOccupied)
                    obj.resources.Add(kv.Value.Data.StoredResource.Type);
                save.objects.Add(obj);
            }

            foreach (var kv in GridManager.Instance.Boxes)
            {
                save.objects.Add(new SavedObject
                {
                    kind = SavedObjectKind.Box,
                    x = kv.Key.x,
                    y = kv.Key.y,
                    resources = Collect(kv.Value.Data.Items)
                });
            }

            foreach (var cat in FindObjectsByType<CatWorker>(FindObjectsSortMode.None))
            {
                var d = cat.Data;
                var sc = new SavedCat
                {
                    id = cat.CatId,
                    specialization = (int)d.Specialization,
                    action = (int)d.Action,
                    inputResource = (int)d.InputResource,
                    product = (int)d.ProductToProduce,
                };
                if (d.SourceCell.HasValue) { sc.hasSource = true; sc.sourceX = d.SourceCell.Value.x; sc.sourceY = d.SourceCell.Value.y; }
                if (d.DestinationCell.HasValue) { sc.hasDestination = true; sc.destX = d.DestinationCell.Value.x; sc.destY = d.DestinationCell.Value.y; }
                save.cats.Add(sc);
            }

            File.WriteAllText(SavePath, JsonUtility.ToJson(save, true));
            Debug.Log($"[SaveManager] Saved to {SavePath}");
        }

        private static List<ResourceType> Collect(IEnumerable<ResourceData> items)
        {
            var list = new List<ResourceType>();
            foreach (var r in items) list.Add(r.Type);
            return list;
        }

        public void Load()
        {
            if (!File.Exists(SavePath))
            {
                Debug.Log("[SaveManager] No save found");
                return;
            }
            var save = JsonUtility.FromJson<SaveGame>(File.ReadAllText(SavePath));
            StartCoroutine(LoadRoutine(save));
        }

        private IEnumerator LoadRoutine(SaveGame save)
        {
            GridManager.Instance.ClearAll();

            foreach (var o in save.objects)
            {
                var cell = new Vector2Int(o.x, o.y);
                switch (o.kind)
                {
                    case SavedObjectKind.Conveyor:
                        GridManager.Instance.SpawnConveyor(cell, (Direction)o.direction);
                        break;
                    case SavedObjectKind.Machine:
                        GridManager.Instance.SpawnMachine(cell);
                        break;
                    case SavedObjectKind.Box:
                        GridManager.Instance.SpawnBox(cell);
                        break;
                }
            }

            yield return null;

            foreach (var o in save.objects)
            {
                var cell = new Vector2Int(o.x, o.y);
                if (o.kind == SavedObjectKind.Conveyor)
                {
                    var c = GridManager.Instance.GetConveyorAt(cell);
                    foreach (var t in o.resources) c?.Data.TryAddResource(new ResourceData(t));
                }
                else if (o.kind == SavedObjectKind.Machine)
                {
                    var m = GridManager.Instance.GetMachineAt(cell);
                    if (o.resources.Count > 0) m?.TryAcceptResource(new ResourceData(o.resources[0]));
                }
                else if (o.kind == SavedObjectKind.Box)
                {
                    var b = GridManager.Instance.GetBoxAt(cell);
                    foreach (var t in o.resources) b?.TryAcceptResource(new ResourceData(t));
                }
            }

            var cats = new List<CatWorker>(FindObjectsByType<CatWorker>(FindObjectsSortMode.None));
            foreach (var sc in save.cats)
            {
                var cat = cats.Find(c => c.CatId == sc.id);
                if (cat == null) continue;

                cat.ResetToIdle();
                cat.SetSpecialization((CatSpecialization)sc.specialization);
                cat.SetProduct((ResourceType)sc.product);
                cat.SetAction((CatAction)sc.action);
                cat.SetSource(sc.hasSource ? new Vector2Int(sc.sourceX, sc.sourceY) : (Vector2Int?)null);
                cat.SetDestination(sc.hasDestination ? new Vector2Int(sc.destX, sc.destY) : (Vector2Int?)null);
            }

            Debug.Log("[SaveManager] Loaded");
        }
    }
}