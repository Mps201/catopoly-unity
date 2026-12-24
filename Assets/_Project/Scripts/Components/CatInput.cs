using UnityEngine;

namespace Catopoly.Components
{
    [RequireComponent(typeof(CatMovement))]
    public class CatInput : MonoBehaviour
    {
        private CatMovement _catMovement;

        private void Awake()
        {
            _catMovement = GetComponent<CatMovement>();
        }

        private void Update()
        {
            if (!Input.GetMouseButtonDown(0))
                return;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, LayerMask.GetMask("Floor")))
            {
                _catMovement.MoveTo(hit.point);
            }
        }
    }
}