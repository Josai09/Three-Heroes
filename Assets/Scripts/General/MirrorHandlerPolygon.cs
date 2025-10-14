using UnityEngine;

public class MirrorHandlerPolygon : MonoBehaviour
{
    private PolygonCollider2D _collider;

    [SerializeField]
    GameObject _target;

    [SerializeField] private float offsetX = 2f; // distance to right side
    private float originalY;

    private float originalX;

    void Awake()
    {
        _collider = GetComponent<PolygonCollider2D>();


        originalY = _collider.offset.y;

        originalX = _collider.offset.x;

    }

    public void SetTarget(GameObject newtarget)
    {

        _target = newtarget;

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

    public void UpdateOffset()
    {

        if (_collider == null || this.transform == null) return;

        // +1 if facing right, -1 if facing left

        if (_target.transform.position.x > this.transform.position.x)
        {

            _collider.offset = new Vector2(offsetX, originalY); // apply offset

        }
        if (_target.transform.position.x < this.transform.position.x)
        {

            _collider.offset = new Vector2(originalX, originalY); // apply offset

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
