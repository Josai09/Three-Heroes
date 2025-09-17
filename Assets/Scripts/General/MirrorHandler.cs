using UnityEngine;

public class MirrorHandler : MonoBehaviour
{
    private BoxCollider2D _collider;
    private Transform _spriteTransform;

    [SerializeField]
    GameObject _target;

    [SerializeField] private float offsetX = 2f; // distance to right side
    private float originalY;

    void Awake()
    {
        _collider = GetComponent<BoxCollider2D>();

        _spriteTransform = transform.parent; // parent is Sprite

        originalY = _collider.offset.y;
    }

    void OnEnable()
    {
        UpdateOffset();  // apply immediately when enabled
    }

    void LateUpdate()
    {
        if (_collider.enabled)
        {
            UpdateOffset();
        }
        
    }

    private void UpdateOffset()
    {

    if (_collider == null || _spriteTransform == null) return;

        // +1 if facing right, -1 if facing left

    if (_target.transform.position.x < this.transform.position.x)
    {

        _collider.offset = new Vector2(offsetX, originalY); // apply offset
        
    }


    /*float dir = Mathf.Sign(_spriteTransform.localScale.x);
    if (dir > 0) // facing right
        {
            _collider.offset = new Vector2(0f, originalY);   // no offset
        }
        else // facing left
        {
            Debug.Log("Jellow");
            _collider.offset = new Vector2(offsetX, originalY); // apply offset
        }*/
    }
}
