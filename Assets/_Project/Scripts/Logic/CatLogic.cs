using UnityEngine;
using Catopoly.Data;
using Catopoly.Data.Enums;

namespace Catopoly.Logic
{
    public class CatLogic
    {
        private const float GroundOffset = 0.5f;
        private readonly CatData _data;

        public CatLogic(CatData data)
        {
            _data = data;
        }

        public void MoveTo(Vector3 targetPosition)
        {
            if (_data.State == CatState.Sleeping || _data.State == CatState.Hungry)
                return;

            _data.State = CatState.Walking;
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
                _data.State = CatState.Idle;
            }
        }

        private Vector3 SnapToGround(Vector3 pos)
        {
            pos.y = GroundOffset;
            return pos;
        }
    }
}