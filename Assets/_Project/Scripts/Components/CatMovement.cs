using UnityEngine;
using Catopoly.Data;
using Catopoly.Logic;

namespace Catopoly.Components
{
    [RequireComponent(typeof(CapsuleCollider))]
    public class CatMovement : MonoBehaviour
    {
        [SerializeField] private int catId = 1;
        [SerializeField] private string catName = "Барсик";
        [SerializeField] private float arrivalThreshold = 0.5f;

        private CatData _data;
        private CatLogic _logic;
        private Vector3? _target;

        public CatData Data => _data;
        private Vector3 _startPosition;

        private void Start()
        {
            _data = new CatData(catId, catName, transform.position);
            _logic = new CatLogic(_data);
            _target = null;
            _startPosition = transform.position;
        }

        private void Update()
        {
            if (_target.HasValue)
            {
                _logic.MoveTo(_target.Value);
            }

            _logic.UpdateMovement(_data.Stats?.MovementSpeed ?? 3f);
            transform.position = _data.Position;
        }

        public void SetTarget(Vector3 target)
        {
            _target = target;
        }

        public void ClearTarget()
        {
            _target = null;
        }

        public bool HasArrived(Vector3 target)
        {
            Vector3 flatPosition = transform.position;
            Vector3 flatTarget = target;
            flatPosition.y = 0;
            flatTarget.y = 0;

            return Vector3.Distance(flatPosition, flatTarget) < arrivalThreshold;
        }

        public void ResetToStart()
        {
            transform.position = _startPosition;
            if (_data != null) _data.Position = _startPosition;
            ClearTarget();
        }
    }
}