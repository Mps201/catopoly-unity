using UnityEngine;
using Catopoly.Data;

namespace Catopoly.Components
{
    [RequireComponent(typeof(CatMovement))]
    public class CatRenderer : MonoBehaviour
    {
        private CatMovement _catMovement;

        private void Awake()
        {
            _catMovement = GetComponent<CatMovement>();
        }

        private void Update()
        {
            CatData data = _catMovement.Data;
            Vector3 direction = data.TargetPosition - data.Position;

            if (direction.magnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
            }
        }
    }
}