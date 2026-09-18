using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Xml;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class creationUser : MonoBehaviour
{
    /// <summary> Current object the camera is rotated around </summary>
    GameObject molecule;
    /// <summary> Current object mouse is interacting with </summary>
    GameObject select;
    /// <summary> <see cref="select"/>'s transform properties </summary>
    Transform focus;
    /// <summary> <see cref="select"/>'s color properties </summary>
    Color focusMaterial;
    /// <summary> Helper list to change color of all <c> Bond </c> sub-objects </summary>
    List<Component> bondSiblings = new List<Component>();

    /// <summary> Look speed modifier </summary>
    public float turnSpeed;
    /// <summary> Panning speed </summary>
    public float PanSpeed = 50f;
    /// <summary> Cumulative pan offset </summary>
    Vector3 panOffset = Vector3.zero;

    /// <summary> Whether or not a <c> Bond </c> has been updated this frame </summary>
    bool bondReplace = false;
    /// <summary> The number of times that <c> Elements </c> or <c> Bonds </c> have been spawned in the molecule </summary>
    int spawnCount = 0;

    /// <summary> Last object hovered over </summary>
    string check;
    /// <summary> Distance from camera to molecule </summary>
    float zoom = 12;
    /// <summary> Number of clicks during <see cref="clickdelay"/> </summary>
    float click = 0;
    /// <summary> Time limit for a double click to register </summary>
    float clickdelay = 0.2f;
    /// <summary> Current time between two clicks </summary>
    float clicktime = 0;
    /// <summary> Tracks mouse </summary>
    Ray ray;
    /// <summary> Object mouse touches </summary>
	RaycastHit hit;

    /// <summary> Whether or not lone pairs are currently visible </summary>
    public static bool lonePairsVisible = false; // Whether or not lone pairs are currently visible

    /// <summary> Whether or not the molecule has been updated recently </summary>
    /// <remarks>Used to keep the lone pairs visible even while editing the molecule </remarks>
    private bool moleculeUpdated = false;
    /// <summary> How many frames have passed since the last time the molecule was updated
    /// <remarks>Used to keep the lone pairs visible even while editing the molecule </remarks>
    private int framesSinceMoleculeUpdated = 0; // used to keep the lone pairs visible even while editing the molecule

    /// <summary> Dictionary for converting <see cref="Element"/> to ids for saving and loading </summary>
    private Dictionary<Element, string> atomIDs = new Dictionary<Element, string>();
    /// <summary> Dictionary for converting ids to <see cref="Element"/> for saving and loading </summary>
    private Dictionary<string, Element> IDToAtom = new Dictionary<string, Element>();

    /// <summary> The first <c> Element </c> to be connected with a new <c> Bond </c> </summary>
    private Element bondParent;

    /// <summary>
    /// Initializes molecule.cml, <see cref="select"/>, and camera position
    /// </summary>
    void Start()
    {
        // clears the molecule.cml file
        FileStream stream = File.Open("./Assets/Resources/molecule.cml", FileMode.OpenOrCreate);
        stream.SetLength(0);
        stream.Close();

        MoleculeManager.Init(GameObject.Find("moleculeBody"));

        // Initializes variables to effectively nothing
        select = GameObject.Find("Main Camera");
        molecule = MoleculeManager.GetMolecule().gameObject;
        focus = MoleculeManager.GetMolecule().gameObject.transform;
        
        // Initializes starting camera position
        transform.position = new Vector3(molecule.transform.position.x,molecule.transform.position.y+1,molecule.transform.position.z-4);
        transform.eulerAngles = new Vector3(0,0,0);
    }

    /// <summary>
    /// Restarts <see cref="creationUser"/> and re-initializes all variables initialized in <see cref="Start"/>
    /// </summary>
    public void Restart()
    {
        // clears the molecule.cml file
        FileStream stream = File.Open("./Assets/Resources/molecule.cml", FileMode.OpenOrCreate);
        stream.SetLength(0);
        stream.Close();

        // Initializes variables to effectively nothing
        select = GameObject.Find("Main Camera");
        molecule = MoleculeManager.GetMolecule().gameObject;
        focus = MoleculeManager.GetMolecule().gameObject.transform;
        
        // Initializes starting camera position
        transform.position = new Vector3(molecule.transform.position.x,molecule.transform.position.y+1,molecule.transform.position.z-4);
        transform.eulerAngles = new Vector3(0,0,0);
    }

    /// <summary>
    /// Manages user input and molecule force interactions each frame update
    /// </summary>
    /// <remarks>
    /// Force interactions should probably be moved elsewhere, it's bad code design. Works for now though!
    /// </remarks>
    void Update()
    { 
        // Camera movement
        if (Input.GetMouseButton(1)) {
            Turning();
        }
        if (Input.GetMouseButton(2)) {

            float xChange = Input.GetAxis("Mouse X");
            float yChange = Input.GetAxis("Mouse Y");

            // Debug.Log("Mouse X: " + xChange + ", Mouse Y: " + yChange);
            
            Panning();
            // Debug.Log("PANNING");
        }
        
        HandleZoom();

        // Uses number bar to reset camera position
        ResetCamera();

        // Manages mouse click and hover interaction
        Hovering();

        // NOTE: All of these keybinds can be subject to change, they are mostly here to test functionality
        // If "s" key is pressed, save molecule
        if(Input.GetKeyDown("s")) {
            Debug.Log("Saving Molecule");
            // TODO: integrate with new molecule system
            MoleculeFileIO.SaveMolecule(new FileInfo("./Assets/Resources/molecule.cml"), MoleculeManager.GetMolecule().gameObject);
        }

        // If "l" key is pressed, load molecule
        if(Input.GetKeyDown("l")) {
            Debug.Log("Loading Molecule");
            // TODO: integrate with new molecule system
            MoleculeFileIO.LoadMolecule(new FileInfo("./Assets/Resources/molecule.cml"));
        }

        // if "p" key is pressed, toggle whether or not lone pairs are shown
        if(Input.GetKeyDown("p")) {
            if(lonePairsVisible) {
                Debug.Log("hiding");
                HideLonePairs();
            }
            else {
                Debug.Log("un-hiding");
                ShowLonePairs();
            }
        }

        // if molecule was updated recently, wait a bit to give everything time to update and then respawn lone pairs
        if(moleculeUpdated) {
            framesSinceMoleculeUpdated++;
            if(framesSinceMoleculeUpdated > molecule.transform.childCount) {
                // Debug.Log("up");
                DeleteLonePairs();
                if(lonePairsVisible) {
                    SpawnLonePairs();
                }
                else {
                    SpawnLonePairs();
                    HideLonePairs();
                }
                framesSinceMoleculeUpdated = 0;
                moleculeUpdated = false;
            }
        }

        Molecule molecule_ = MoleculeManager.GetMolecule();

        List<Element> elements = molecule_.GetComponentsInChildren<Element>().ToList();

        if (elements.Count > 0)
        {

            Vector3 totalPosition = Vector3.zero;
            foreach (Element element in elements) totalPosition += element.transform.position;
            Vector3 averagePosition = totalPosition / elements.Count;
            foreach (Element element in elements) element.transform.position -= averagePosition;

        }

    }

    /// <summary>
    /// Makes all <see cref="LonePairs"/> in the molecule visible
    /// </summary>
    void ShowLonePairs() {
        foreach(Transform item in molecule.transform) {
            if(item.tag.Equals("Lone Pair")) {
                item.gameObject.SetActive(true);
            }
        }
        lonePairsVisible = true;
    }

    /// <summary>
    /// Hides all <see cref="LonePairs"/> in the molecule
    /// </summary>
    void HideLonePairs() {
        foreach(Transform item in molecule.transform) {
            if(item.tag.Equals("Lone Pair")) {
                item.gameObject.SetActive(false);
            }
        }
        lonePairsVisible = false;
    }

    /// <summary>
    /// Spawns <see cref="LonePairs"/> around each <see cref="Element"/>
    /// </summary>
    void SpawnLonePairs() {
        foreach(Transform item in molecule.transform) {
            if(item.tag.Equals("Element")) {
                // item.gameObject.GetComponent<Elements>()?.ShowLonePairs();
            }
        }
        lonePairsVisible = true;
    }

    /// <summary>
    /// Deletes all <see cref="LonePairs"/> in the molecule
    /// </summary>
    void DeleteLonePairs() {
        foreach(Transform item in molecule.transform) {
            if(item.tag.Equals("Lone Pair")) {
                Destroy(item.gameObject);
            }
        }

    }
    
    /// <summary>
    /// Uses the number bar to reset the camera position
    /// </summary>
    void ResetCamera() {

        if (Input.GetKeyDown(KeyCode.Alpha1)) {
            panOffset = Vector3.zero;  // To store cumulative pan offset
            transform.position = new Vector3(molecule.transform.position.x,molecule.transform.position.y,molecule.transform.position.z-zoom);
            transform.eulerAngles = new Vector3(0,0,0);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2)) {
            panOffset = Vector3.zero;  // To store cumulative pan offset
            transform.position = new Vector3(molecule.transform.position.x-zoom,molecule.transform.position.y,molecule.transform.position.z);
            transform.eulerAngles = new Vector3(0, 90, 0);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3)) {
            panOffset = Vector3.zero;  // To store cumulative pan offset
            transform.position = new Vector3(molecule.transform.position.x+zoom,molecule.transform.position.y,molecule.transform.position.z);
            transform.eulerAngles = new Vector3(0, -90, 0);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4)) {
            panOffset = Vector3.zero;  // To store cumulative pan offset
            transform.position = new Vector3(molecule.transform.position.x,molecule.transform.position.y,molecule.transform.position.z+zoom);
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
    }

    /// <summary>
    /// Rotates the camera around the center point
    /// </summary>
    void Turning() {
        // Debug.Log("turn");
        float xChange = Input.GetAxis("Mouse X") * turnSpeed * Time.deltaTime;
        float yChange = Input.GetAxis("Mouse Y") * turnSpeed * Time.deltaTime;

        transform.position = focus.position - (transform.forward * zoom) + panOffset;
        transform.RotateAround(focus.position, Vector3.up, xChange);
        transform.RotateAround(focus.position, transform.right, -yChange);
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
        transform.position = focus.position - (transform.forward * zoom) + panOffset;

        // Debug.Log("Camera Position: " + transform.position);  // Debug to track camera position changes
    }

    /// <summary>
    /// Zooms in and out of the focus point
    /// </summary>
    void HandleZoom() {
        // Changes distance of camera with scroll wheel input
        zoom -= (Input.mouseScrollDelta.y * 1);
        zoom = Mathf.Clamp(zoom, 2, 100);
        transform.position = focus.position - (transform.forward * zoom)+ panOffset;

    }

    /// <summary>
    /// Master function for handling what happens when the mouse is hovering over a <see cref="GameObject"/>
    /// </summary>
    void Hovering() {
        ray = Camera.main.ScreenPointToRay(Input.mousePosition);	
        if (Physics.Raycast(ray, out hit)) { // Hovering over object 
            // If "b" key is pressed, try and make a new bond
            if(Input.GetKeyDown("b")) {
                Debug.Log("b");
                // If hovered object is an Element, keep going
                if(select.CompareTag("Element")) {
                    // If bondParent is null, set it
                    if(bondParent == null) {
                        bondParent = select.GetComponent<Element>();
                        Debug.Log("bonding " + bondParent.name);
                    }
                    else if(select.GetComponent<Element>().Equals(bondParent)) { // If bondParent == select, cancel bonding
                        bondParent = null;
                        Debug.Log("cancelling bond");
                    }
                    else { // else make the bond between bondParent and select
                           // If bondParent and select can bond more, bond them
                        
                        // TODO: reimplement this check
                        
                        // if(select.GetComponent<Elements>().CanBondMore() && bondParent.CanBondMore()) {
                            // If select and bondParent are already bonded, skip bonding
                            bool bonded = false;
                            foreach(Element neighbor in MoleculeManager.GetMolecule().GetNeighbors(select.GetComponent<Element>())) {
                                if(neighbor.Equals(bondParent)) {
                                    bonded = true;
                                }
                            }
                            if(!bonded) { // if select and bondParent are not already bonded
                                
                                MoleculeManager.GetMolecule().CreateBond(bondParent, select.GetComponent<Element>(), 1);

                                bondParent = null;
                            }
                        // }
                    }
                }
            }
            if (select != null && check != hit.collider.gameObject.name) { // Don't check if already hovering this object
                // Swaps current color and highlight
                select.GetComponent<Renderer>().material.color = focusMaterial;
                if (select.tag == "Bond" && bondSiblings != null)   {
                    foreach(Renderer bond in bondSiblings) {
                        bond.material.color = focusMaterial;
                    }
                }

                select = GameObject.Find(hit.collider.gameObject.name);

                bondSiblings.Clear();
                foreach (Transform bond in hit.collider.transform) {
                    if (bond.tag == "Bond") {
                        bondSiblings.Add(bond.gameObject.GetComponent<Renderer>());
                    }
                }

                focusMaterial = select.GetComponent<Renderer>().material.color;
                if (select.tag == "Bond" && bondSiblings != null)   {
                    foreach (Renderer bond in bondSiblings) {
                        bond.material.color = new Color(1.75f, 1.75f, 1.75f, 0f);
                    }
                    
                } else {
                    select.GetComponent<Renderer>().material.color = new Color(1.75f, 1.75f, 1.75f, 0f);
                }
                
                bondReplace = false;

                // If left clicks object
                if (Input.GetMouseButtonUp(0)) {
                    Clicking();
                }
                check = hit.collider.gameObject.name;
                if (bondReplace) {
                    select = GameObject.Find("Main Camera");
                }

            } else { // Only allow click interaction after initial hover
                if (Input.GetMouseButtonUp(0)) {
                    Clicking();
                }
                if (bondReplace) {
                    select = GameObject.Find("Main Camera");
                }
            }
        } else { // No hovering
            // Debug.Log("Not Hovering");
            if (select != null && select.name != "Main Camera") {
                select.GetComponent<Renderer>().material.color = focusMaterial;
                foreach (Renderer bond in bondSiblings) {
                        bond.material.color = focusMaterial;
                }
            }
            select = GameObject.Find("Main Camera");
            check = "";
        }
    }
    /// <summary>
    /// Determines single click vs double click and calls <see cref="Interacting"/> accordingly
    /// </summary>
    void Clicking() {
        click++;
        if (click == 1) { // If 1 clikc run 1 click interaction
            clicktime = Time.time;
            Interacting(1);
        } 

        if (click > 1 && Time.time - clicktime < clickdelay) // If 2 clicks run double click interaction
        {
            click = 0;
            clicktime = 0;
            Interacting(2);
        } else if (click > 2 || Time.time - clicktime > clickdelay) { // If > 2 clicks above clickdelay reset click stats
            click = 1;
            clicktime = Time.time;
            Interacting(1);
        }
    }

    /// <summary>
    /// Master function for handling what happens when a <see cref="GameObject"/> is clicked
    /// </summary>
    /// <param name="clicknumber"> The number of clicks (one or two) </param>
    void Interacting(int clicknumber) {
        ray = GetComponent<Camera>().ScreenPointToRay(Input.mousePosition);
        if (clicknumber == 1) { // 1 click interaction
            if (Physics.Raycast(ray, out hit)) {
                if(!Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.LeftShift)) {
                    if(hit.transform.tag.Equals("Element")) {
                        Element script = hit.collider.gameObject.GetComponent<Element>();
                        Element element = MoleculeUtil.CreateElementInstance(selectElement.element);
                        element.gameObject.name = selectElement.element + " " + (int)Random.Range(0f, 10000f);
                        MoleculeManager.GetMolecule().AddElement(script, element);
                        spawnCount++;
                        moleculeUpdated = true;
                    }
                    else if(hit.transform.tag.Equals("Bond")) {
                        Bonds script = hit.collider.gameObject.GetComponent<Bonds>();
                        script.CycleBondOrder(spawnCount);
                        spawnCount++;
                        bondReplace = true;
                        moleculeUpdated = true;
                    }
                    else {
                        // Debug.Log("clicked neither a bond nor an element");
                    }
                }
                else if(Input.GetKey(KeyCode.LeftShift)){
                    Element script = hit.collider.gameObject.GetComponent<Element>();
                    MoleculeManager.GetMolecule().RemoveElement(script);
                    moleculeUpdated = true;
                }
            }
        } else if (clicknumber == 2) { // 2 click interaction
            if (Physics.Raycast(ray, out hit) && Input.GetKey(KeyCode.LeftControl)) {
                molecule = GameObject.Find(hit.collider.gameObject.name);
                focus = GameObject.Find(hit.collider.gameObject.name).transform;
                panOffset = Vector3.zero;
            }
        }
    }
}