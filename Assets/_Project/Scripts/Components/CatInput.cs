using UnityEngine;
using Catopoly.Components;

namespace Catopoly.Components
{
    [RequireComponent(typeof(CatMovement))]
    public class CatInput : MonoBehaviour
    {
        [SerializeField] private CatMovement catMovement;

        private void Update()
        {
            if (!Input.GetMouseButtonDown(0))
                return;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, LayerMask.GetMask("Floor")))
            {
                catMovement.MoveTo(hit.point);
            }
        }
    }
}