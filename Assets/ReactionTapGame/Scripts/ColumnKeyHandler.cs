using UnityEngine;

/// <summary>
/// Moves TapCollector (with Collector) to the pressed column.
/// Collection is handled by Collector via trigger overlap.
/// </summary>
public class ColumnKeyHandler : MonoBehaviour
{
    [SerializeField] private Transform tapCollector;
    [SerializeField] private Collider2D collectorCollider;

    [Header("Hit Zone")]
    [SerializeField] private float hitZoneY = -3.6f;

    [Header("Columns")]
    [SerializeField] private float[] columnX = { -2.625f, -0.875f, 0.875f, 2.625f };
    [SerializeField] private KeyCode[] columnKeys = { KeyCode.A, KeyCode.S, KeyCode.D, KeyCode.F };

    private void Awake()
    {
        if (tapCollector == null)
        {
            GameObject collectorObject = GameObject.Find("TapCollector");
            if (collectorObject != null)
                tapCollector = collectorObject.transform;
        }

        if (collectorCollider == null && tapCollector != null)
            collectorCollider = tapCollector.GetComponent<Collider2D>();
    }

    private void Update()
    {
        for (int i = 0; i < columnKeys.Length && i < columnX.Length; i++)
        {
            if (Input.GetKeyDown(columnKeys[i]))
                MoveCollectorToColumn(i);
        }
    }

    private void MoveCollectorToColumn(int columnIndex)
    {
        if (tapCollector == null) return;

        tapCollector.position = new Vector3(columnX[columnIndex], hitZoneY, tapCollector.position.z);
        Physics2D.SyncTransforms();
        RefreshCollectorTrigger();
    }

    private void RefreshCollectorTrigger()
    {
        if (collectorCollider == null) return;

        collectorCollider.enabled = false;
        collectorCollider.enabled = true;
    }

    private void OnDrawGizmosSelected()
    {
        if (columnX == null) return;

        Gizmos.color = new Color(0f, 1f, 0.3f, 0.35f);
        foreach (float x in columnX)
            Gizmos.DrawWireSphere(new Vector3(x, hitZoneY, 0f), 0.45f);
    }
}
