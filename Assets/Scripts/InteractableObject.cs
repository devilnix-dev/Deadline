using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class InteractableObject : MonoBehaviour
{
    [Header("Настройки")]
    [Tooltip("Максимальная дистанция взаимодействия")]
    public float interactionDistance = 5f;

    [Tooltip("Подсвечивать объект при наведении")]
    public bool highlightOnHover = true;

    [Tooltip("Цвет подсветки")]
    public Color highlightColor = new Color(1f, 0.8f, 0.2f, 1f);

    [Header("События")]
    [Tooltip("Что происходит при клике")]
    public UnityEvent onInteract;

    [Tooltip("Что происходит при наведении")]
    public UnityEvent onHoverEnter;

    [Tooltip("Что происходит когда наведение убрано")]
    public UnityEvent onHoverExit;
    
    [Tooltip("Что происходит при закрытии объекта")]
    public UnityEvent onClose;

    private Renderer _renderer;
    private Material _material;
    private Color _originalColor;
    private bool _isHovered;
    
    private Spawner _spawner;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        if (_renderer != null)
        {
            _material = _renderer.material;
            _originalColor = _material.color;
        }
        
        _spawner = GetComponent<Spawner>();
        if (_spawner == null)
        {
            _spawner = GetComponentInParent<Spawner>();
        }
    }

    public void OnHover(bool hovering)
    {
        if (InteractionManager.Instance != null && InteractionManager.Instance.IsInteractionActive)
        {
            bool isThisObjectActive = InteractionManager.Instance.IsActive(_spawner);
            
            if (!isThisObjectActive)
            {
                if (_isHovered) 
                {
                    _isHovered = false;
                    if (highlightOnHover && _material != null) _material.color = _originalColor;
                    onHoverExit?.Invoke();
                }
                return; 
            }
        }

        if (_isHovered == hovering) return;
        _isHovered = hovering;

        if (highlightOnHover && _material != null)
        {
            _material.color = hovering ? highlightColor : _originalColor;
        }

        if (hovering)
            onHoverEnter?.Invoke();
        else
            onHoverExit?.Invoke();
    }

    public void Interact()
    {
        if (_spawner == null)
        {
            Debug.LogWarning($"[InteractableObject] Компонент Spawner не найден на объекте {gameObject.name}");
            return;
        }

        if (InteractionManager.Instance != null)
        {
            if (!InteractionManager.Instance.TryStartInteraction(_spawner))
            {
                return;
            }
        }

        onInteract?.Invoke();
    }

    public void Close()
    {
        onClose?.Invoke();
        if (InteractionManager.Instance != null && _spawner != null)
        {
            InteractionManager.Instance.EndInteraction(_spawner);
        }
    }
}