using UnityEngine;
using TMPro;

public class TelescopeController : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float normalFOV = 60f;
    [SerializeField] private float zoomedFOV = 15f;
    [SerializeField] private float minZoomFOV = 10f;
    [SerializeField] private float maxZoomFOV = 30f;
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float scrollSensitivity = 2f;
    
    [Header("Raycast Settings")]
    [SerializeField] private float maxDistance = 100f;
    [SerializeField] private LayerMask detectableLayers;
    
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private GameObject telescopeOverlay;
    
    private bool isZoomed = false;
    private float currentZoomFOV;
    private float targetFOV;
    
    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
        
        currentZoomFOV = zoomedFOV;
        targetFOV = normalFOV;
        
        // Hide telescope UI at start
        if (crosshair != null)
            crosshair.SetActive(false);
        if (telescopeOverlay != null)
            telescopeOverlay.SetActive(false);
        if (distanceText != null)
            distanceText.text = "";
    }
    
    void Update()
    {
        HandleTelescopeInput();
        HandleZoomScroll();
        SmoothZoom();
        
        if (isZoomed && Input.GetMouseButtonDown(0))
        {
            MeasureDistance();
        }
    }
    
    void HandleTelescopeInput()
    {
        // Right click to toggle telescope
        if (Input.GetMouseButtonDown(1))
        {
            isZoomed = !isZoomed;
            
            if (isZoomed)
            {
                targetFOV = currentZoomFOV;
                if (crosshair != null)
                    crosshair.SetActive(true);
                if (telescopeOverlay != null)
                    telescopeOverlay.SetActive(true);
            }
            else
            {
                targetFOV = normalFOV;
                if (crosshair != null)
                    crosshair.SetActive(false);
                if (telescopeOverlay != null)
                    telescopeOverlay.SetActive(false);
                if (distanceText != null)
                    distanceText.text = "";
            }
        }
    }
    
    void HandleZoomScroll()
    {
        if (!isZoomed) return;
        
        // Scroll to adjust zoom level
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        
        if (scroll != 0)
        {
            currentZoomFOV -= scroll * scrollSensitivity;
            currentZoomFOV = Mathf.Clamp(currentZoomFOV, minZoomFOV, maxZoomFOV);
            targetFOV = currentZoomFOV;
        }
    }
    
    void SmoothZoom()
    {
        mainCamera.fieldOfView = Mathf.Lerp(mainCamera.fieldOfView, targetFOV, Time.deltaTime * zoomSpeed);
    }
    
    void MeasureDistance()
    {
        Ray ray = mainCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit, maxDistance, detectableLayers))
        {
            float distance = Vector3.Distance(transform.position, hit.point);
            string objectName = hit.collider.gameObject.name;
            
            if (distanceText != null)
            {
                distanceText.text = $"Object: {objectName}\nDistance: {distance:F2}m";
            }
            
            Debug.Log($"Measured: {objectName} at {distance:F2}m");
        }
        else
        {
            if (distanceText != null)
            {
                distanceText.text = "No object detected";
            }
        }
    }
    
    void OnDrawGizmos()
    {
        if (isZoomed && mainCamera != null)
        {
            Gizmos.color = Color.yellow;
            Vector3 direction = mainCamera.transform.forward;
            Gizmos.DrawRay(mainCamera.transform.position, direction * maxDistance);
        }
    }
}