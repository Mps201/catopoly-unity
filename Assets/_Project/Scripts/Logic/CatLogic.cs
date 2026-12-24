using UnityEngine;
using Catopoly.Data;
using Catopoly.Data.Enums;

namespace Catopoly.Logic
{
    public class CatLogic
    {
        private const float GroundOffset = 0.5f;

        public float SatietyDecayRate { get; set; } = 2f;
        public float MoodDecayRate { get; set; } = 1f;
        public float WoolProductionTime { get; set; } = 10f;

        private readonly CatData _data;

        public CatLogic(CatData data)
        {
            _data = data;
        }

        public void MoveTo(Vector3 targetPosition)
        {
            if (_data.State == CatState.Sleeping || _data.State == CatState.Hungry)
                return;

            _data.SetState(CatState.Walking);
            _data.TargetPosition = SnapToGround(targetPosition);
        }

        public void UpdateMovement(float speed)
        {
            if (_data.State != CatState.Walking)
                return;

            _data.Position = Vector3.MoveTowards(_data.Position, _data.TargetPosition, speed * Time.deltaTime);

            if (Vector3.Distance(_data.Position, _data.TargetPosition) < 0.01f)
            {
                _data.Position = _data.TargetPosition;
                _data.SetState(CatState.Idle);
            }
        }

        public void Update(float deltaTime)
        {
            if (_data.Satiety > 0f)
                _data.SetSatiety(_data.Satiety - SatietyDecayRate * deltaTime);

            if (_data.Satiety <= 0f && _data.State != CatState.Hungry)
                _data.SetState(CatState.Hungry);

            if (_data.Mood > 0f)
                _data.SetMood(_data.Mood - MoodDecayRate * deltaTime);

            if (_data.Satiety > 0f && _data.State != CatState.Hungry)
            {
                _data.SetWoolTimer(_data.WoolTimer + deltaTime);

                if (_data.WoolTimer >= WoolProductionTime)
                    _data.ConsumeWool();
            }
        }

        public void Feed(float amount)
        {
            _data.SetSatiety(_data.Satiety + amount);
            if (_data.State == CatState.Hungry && _data.Satiety > 0f)
                _data.SetState(CatState.Idle);
        }

        public void Pet(float amount)
        {
            _data.SetMood(_data.Mood + amount);
        }

        private Vector3 SnapToGround(Vector3 pos)
        {
            pos.y = GroundOffset;
            return pos;
        }
    }
}