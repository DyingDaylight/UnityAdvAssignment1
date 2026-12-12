using UnityEngine;
using UnityEngine.InputSystem;

public class ClickToMoveController : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private AgentController selectedAgent;
    [SerializeField] private Transform selectionIndicator;
    [SerializeField] private GameObject clickMarkerPrefab;
    [SerializeField] private float markerLifetime = 1.2f;

    private GameObject activeMarker;

    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void Start()
    {
        if (selectedAgent != null)
            SelectAgent(selectedAgent);
    }

    private void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (!Physics.Raycast(ray, out RaycastHit hit))
            return;

        AgentController clickedAgent = hit.collider.GetComponentInParent<AgentController>();
        if (clickedAgent != null)
        {
            SelectAgent(clickedAgent);
            return;
        }

        if (selectedAgent != null)
        {
            selectedAgent.MoveTo(hit.point);
            SpawnMarker(hit.point);
        }
    }

    private void SelectAgent(AgentController agent)
    {
        selectedAgent = agent;

        if (selectionIndicator != null)
        {
            selectionIndicator.gameObject.SetActive(true);
            selectionIndicator.SetParent(agent.transform);
            selectionIndicator.localPosition = new Vector3(0f, 0.02f, 0f);
        }
    }

    private void SpawnMarker(Vector3 position)
    {
        if (activeMarker != null)
            Destroy(activeMarker);

        if (clickMarkerPrefab != null)
        {
            activeMarker = Instantiate(clickMarkerPrefab, position + Vector3.up * 0.05f, Quaternion.identity);
            Destroy(activeMarker, markerLifetime);
        }
    }
}