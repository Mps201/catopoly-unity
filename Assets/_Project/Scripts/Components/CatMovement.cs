using UnityEngine;
using Catopoly.Data;
using Catopoly.Data.Enums;
using Catopoly.Logic;

namespace Catopoly.Components
{
    [RequireComponent(typeof(CapsuleCollider))]
    public class CatMovement : MonoBehaviour
    {
        [SerializeField] private int catId = 1;
        [SerializeField] private string catName = "Барсик";
        [SerializeField] private float moveSpeed = 3f;
        [SerializeField] private float feedAmount = 30f;
        [SerializeField] private float petAmount = 20f;
        [SerializeField] private float satietyDecayRate = 2f;
        [SerializeField] private float moodDecayRate = 1f;
        [SerializeField] private float woolProductionTime = 10f;

        private CatData _data;
        private CatLogic _logic;

        public CatData Data => _data;
        public float WoolProductionTime => woolProductionTime;

        private void Awake()
        {
            _data = new CatData(catId, catName, transform.position);
            _logic = new CatLogic(_data)
            {
                SatietyDecayRate = satietyDecayRate,
                MoodDecayRate = moodDecayRate,
                WoolProductionTime = woolProductionTime
            };
            _data.OnWoolReady += HandleWoolReady;
        }

        private void OnDestroy()
        {
            _data.OnWoolReady -= HandleWoolReady;
        }

        private void Update()
        {
            _logic.Update(Time.deltaTime);
            _logic.UpdateMovement(moveSpeed);
            transform.position = _data.Position;
        }

        public void MoveTo(Vector3 targetPosition)
        {
            _logic.MoveTo(targetPosition);
        }

        public void Feed()
        {
            _logic.Feed(feedAmount);
        }

        public void Pet()
        {
            _logic.Pet(petAmount);
        }

        private void HandleWoolReady()
        {
            if (ResourceService.Instance != null && ResourceService.Instance.Manager != null)
                ResourceService.Instance.Manager.Add(ResourceType.Wool, 1);
        }
    }
}