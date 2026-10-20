using Core;
using UnityEngine;
using Random = UnityEngine.Random;

public class creationUser : MonoBehaviour
{
    
    /// <summary> Distance from camera to molecule </summary>
    float zoom = 12;
    
    /// <summary> <see cref="select"/>'s transform properties </summary>
    Vector3 focus;

    /// <summary> Look speed modifier </summary>
    public float turnSpeed;
    /// <summary> Panning speed </summary>
    public float PanSpeed = 50f;
    /// <summary> Cumulative pan offset </summary>
    Vector3 panOffset = Vector3.zero;

    private float lastClickTime = 0;

    private const float doubleClickInterval = 0.2f;
    
    void Update() 
    {
        HandleMouseInput();
        HandleKeyInput();
    }

    void HandleMouseInput()
    {
        if (Input.GetMouseButton(1)) Turning();
        if (Input.GetMouseButton(2)) Panning();
        HandleZoom();
        CheckHovering();
    }

    void HandleKeyInput()
    {
        HandleResetCamera();
        if (Input.GetKeyDown(KeyCode.S) && Input.GetKey(KeyCode.LeftControl)) CreationFunctions.Save(); // CTRL+S
        if (Input.GetKeyDown(KeyCode.O) && Input.GetKey(KeyCode.LeftControl)) CreationFunctions.Load(); // CTRL+O
        if (Input.GetKeyDown(KeyCode.P)) CreationFunctions.ToggleLonePairVisibility();
        if (Input.GetKeyDown(KeyCode.B)) CreationFunctions.CreateBond();
    }
    
    /// <summary>
    /// Rotates the camera around the center point
    /// </summary>
    void Turning() {
        // Debug.Log("turn");
        float xChange = Input.GetAxis("Mouse X") * turnSpeed * Time.deltaTime;
        float yChange = Input.GetAxis("Mouse Y") * turnSpeed * Time.deltaTime;

        transform.position = focus - (transform.forward * zoom) + panOffset;
        transform.RotateAround(focus, Vector3.up, xChange);
        transform.RotateAround(focus, transform.right, -yChange);
    }

    /// <summary>
    /// Pans the camera
    /// </summary>
    void Panning() {
        // Debug.Log("pan");
        // Get the mouse movement deltas in screen space
        float xChange = Input.GetAxis("Mouse X") * PanSpeed * Time.deltaTime;
        float yChange = Input.GetAxis("Mouse Y") * PanSpeed * Time.deltaTime;

        // Move the camera based on the right and up vectors, which correspond to horizontal and vertical panning
        Vector3 move = (transform.right * -xChange) + (transform.up * -yChange);

        // Apply the movement to the camera's position
        panOffset += move;

        // Update the camera's position with the new pan offset
        transform.position = focus - (transform.forward * zoom) + panOffset;

        // Debug.Log("Camera Position: " + transform.position);  // Debug to track camera position changes
    }

    /// <summary>
    /// Zooms in and out of the focus point
    /// </summary>
    void HandleZoom() {
        // Changes distance of camera with scroll wheel input
        zoom -= (Input.mouseScrollDelta.y * 1);
        zoom = Mathf.Clamp(zoom, 2, 100);
        transform.position = focus - (transform.forward * zoom)+ panOffset;

    }
    
    /// <summary>
    /// Uses the number bar to reset the camera position
    /// </summary>
    void HandleResetCamera()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) ResetCamera(0, -zoom, 0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) ResetCamera(-zoom, 0, 90);
        if (Input.GetKeyDown(KeyCode.Alpha3)) ResetCamera(zoom, 0, -90);
        if (Input.GetKeyDown(KeyCode.Alpha4)) ResetCamera(0, zoom, 180);
    }

    void ResetCamera(float xOffset, float zOffset, float midAngle)
    {
        panOffset = Vector3.zero;  // To store cumulative pan offset
        transform.position = MoleculeManager.GetMolecule().transform.position + new Vector3(xOffset, 0, zOffset);
        transform.eulerAngles = new Vector3(0,midAngle,0);
    }

    void CheckHovering()
    {
        Camera mainCamera = Camera.main;
        if (!mainCamera) return;
        Ray mouseRay = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(mouseRay, out RaycastHit mouseHitInfo))
        {
            GameObject hoveredObject = mouseHitInfo.collider.gameObject;
            CreationFunctions.Select(hoveredObject);
            if (Input.GetMouseButtonUp(0)) Clicking(hoveredObject);
        }
        else CreationFunctions.Deselect();
    }

    void Clicking(GameObject clickedObject)
    {
        
        float clickDelay = Time.time - lastClickTime;
        if (clickDelay < doubleClickInterval)
        {
            // double click
            // but nothing uses it right now
        }
        lastClickTime = Time.time;
        
        if (clickedObject.TryGetComponent(out Element element))
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                // Delete the selected element
                MoleculeManager.GetMolecule().RemoveElement(element);
            }
            else
            {
                if (!MoleculeUtil.CanElementBondMore(MoleculeManager.GetMolecule(), element))
                {
                    Debug.Log("parent element cannot bond more!");
                    return;
                }
                // Create a new element, connected to the selected element
                Element newElement = MoleculeUtil.CreateElementInstance(selectElement.element);
                newElement.name = selectElement.element + " " + (int)Random.Range(0f, 10000f);
                MoleculeManager.GetMolecule().AddElement(element, newElement);
                ElementForce.MoveObjectToIdealPosition(MoleculeManager.GetMolecule(), newElement, element.transform.position);
            }
        }
        if (clickedObject.TryGetComponent(out Bond bond))
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                MoleculeManager.GetMolecule().DestroyBond(bond, false);
            }
            else
            {
                CreationFunctions.CycleBondOrder(MoleculeManager.GetMolecule(), bond);
            }

        }
        
    }

    /// <summary>
    /// Initializes molecule.cml, <see cref="select"/>, and camera position
    /// </summary>
    void Start()
    {

        MoleculeManager.Init(GameObject.Find("moleculeBody"));
        
        focus = new Vector3(0,0,0);
        
        // Initializes starting camera position
        transform.position = new Vector3(0,1,-4);
        transform.eulerAngles = new Vector3(0,0,0);
    }

    /// <summary>
    /// Restarts <see cref="creationUser"/> and re-initializes all variables initialized in <see cref="Start"/>
    /// </summary>
    public void Restart()
    {
        
        focus = new Vector3(0,0,0);
        
        // Initializes starting camera position
        transform.position = new Vector3(0,1,-4);
        transform.eulerAngles = new Vector3(0,0,0);
    }

}