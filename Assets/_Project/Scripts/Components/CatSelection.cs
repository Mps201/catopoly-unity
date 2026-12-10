using UnityEngine;

namespace Catopoly.Components
{
    [RequireComponent(typeof(CatWorker))]
    public class CatSelection : MonoBehaviour
    {
        private CatWorker _worker;
        private Collider _collider;

        private void Awake()
        {
            _worker = GetComponent<CatWorker>();
            _collider = GetComponent<Collider>();
        }

        private void Update()
        {
            if (!Input.GetMouseButtonDown(0))
                return;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider == _collider)
                {
                    _worker.Select();
                }
            }
        }
    }
}