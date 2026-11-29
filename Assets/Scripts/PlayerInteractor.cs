using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [Tooltip("Камера игрока (если не задана — Camera.main)")]
    public Camera playerCamera;

    [Tooltip("Максимальная дистанция клика")]
    public float maxDistance = 10f;

    [Tooltip("Слой, на котором находятся интерактивные объекты")]
    public LayerMask interactableLayer = ~0;

    private InteractableObject _currentHovered;

    private void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    private void Update()
    {
        HandleHover();

        if (Input.GetMouseButtonDown(0))
            HandleClick();
    }

    private void HandleHover()
    {
        InteractableObject hitObject = RaycastForInteractable();

        // Смена объекта при наведении
        if (hitObject != _currentHovered)
        {
            if (_currentHovered != null)
                _currentHovered.OnHover(false);

            _currentHovered = hitObject;

            if (_currentHovered != null)
                _currentHovered.OnHover(true);
        }
    }

    private void HandleClick()
    {
        if (_currentHovered != null)
        {
            float dist = Vector3.Distance(playerCamera.transform.position, _currentHovered.transform.position);
            if (dist <= _currentHovered.interactionDistance)
            {
                _currentHovered.Interact();
            }
        }
    }

    private InteractableObject RaycastForInteractable()
    {
        if (playerCamera == null) return null;

        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, interactableLayer))
        {
            return hit.collider.GetComponentInParent<InteractableObject>();
        }

        return null;
    }
}