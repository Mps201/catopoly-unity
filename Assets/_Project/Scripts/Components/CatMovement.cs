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
        [SerializeField] private float moveSpeed = 3f;

        private CatData _data;
        private CatLogic _logic;

        public CatData Data => _data;

        private void Awake()
        {
            _data = new CatData(catId, catName, transform.position);
            _logic = new CatLogic(_data);
        }

        private void Update()
        {
            _logic.UpdateMovement(moveSpeed);
            transform.position = _data.Position;
        }

        public void MoveTo(Vector3 targetPosition)
        {
            _logic.MoveTo(targetPosition);
        }
    }
}