using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

public class creationMenu : MonoBehaviour
{
    public GameObject Camera;
    public GameObject pause_menu;

    public GameObject mini_menu;
    public GameObject table_menu;
    public GameObject preset_menu;
    public GameObject general_info;

    public GameObject preset_dropdown;
    public static bool isPaused;

    public bool isLogic;
    // Start is called before the first frame update
    
    public bool simplified = false;    //simplified version

    public static bool molMini = false; //toggle for makeAMolecule, will probably end up making a separate menu for different mini games

    public bool orthographic = false;
    public GameObject ortho;
    public GameObject persp;

    private Scene scene;
    
    /// <summary> Where the values of ElementMaterials.csv are stored at runtime.
    /// Used to determine what material an element should have. </summary>
    private string[] elementMaterials;

    /// <param name="id"> The element ID for which to get the material. (One-indexed; e.g. Oxygen=8.) </param>
    /// <returns> The name of the material associated with that atomic number. </returns>
    /// <exception cref="IndexOutOfRangeException"> If an invalid id is given. </exception>
    public string GetElementMaterial(int id)
    {
        // keep in mind atomic numbers start at 1
        if (id < 1 || id > elementMaterials.Length)
            throw new IndexOutOfRangeException("Requested material for invalid element id " +
                                               id + "; must be from 1-" + elementMaterials.Length + " inclusive");
        return elementMaterials[id - 1];
    }

    /// <summary> The path to the element material file. </summary>
    private const string elementMaterialFileLocation =
        "Assets/Resources/Materials/ElementMaterials.csv";

    void Start()
    {
        // Pauses time and brings up menu
        Time.timeScale = 1;
        isPaused = false;
        isLogic = true;
        pause_menu.SetActive(false);
        table_menu.SetActive(false);
        preset_menu.SetActive(false);

        // loads minigame menu from prefab
        mini_menu = Instantiate(AssetDatabase.LoadAssetAtPath("Assets/Resources/Minigames_Menu.prefab", typeof(GameObject)) as GameObject);
        (mini_menu.GetComponent<MinigameSelectionButtons>() as MinigameSelectionButtons).previousMenu = pause_menu;
        
        // initialize elementMaterials from ElementMaterials.csv
        elementMaterials = File.ReadAllLines(elementMaterialFileLocation);
        // each string seems to be one character too long? some weird newline behavior
        // fix this by invoking Trim() for each element
        for (var materialIndex = 0; materialIndex < elementMaterials.Length; materialIndex++)
            elementMaterials[materialIndex] = elementMaterials[materialIndex].Trim();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !table_menu.activeSelf) {
            LoadPauseMenu();
        } else if (Input.GetKeyDown(KeyCode.Tab) && !pause_menu.activeSelf) {
           LoadTableMenu();
        }

    }

    public void PressSimplified()
    {
        GameObject molecule = MoleculeManager.GetMolecule().gameObject;
        if(!simplified) {    // now simplified
            simplified = false;

        } else {            // now not simplified

            simplified = true;
        }
    }

    public void makeAMolecule() {
        GameObject molecule = MoleculeManager.GetMolecule().gameObject;
        if(!molMini) {
            molMini = false;
        } else {
            molMini = true;
        }
    }

    public void LoadPauseMenu()
    {
        if (!isPaused) {
            Time.timeScale = 0;
            pause_menu.SetActive(true);
            mini_menu.SetActive(false);

            ortho.SetActive(orthographic);
            persp.SetActive(!orthographic);

            isPaused = true;
        } else {
            Time.timeScale = 1;
            pause_menu.SetActive(false);
            isPaused = false;
        }
        
    }

    public void LoadMiniGameMenu() {
        mini_menu.SetActive(true);
        pause_menu.SetActive(false);    
        LoadPauseMenu();
        
    }
    
    public void UnloadMiniGameMenu() {

        mini_menu.SetActive(false);
        pause_menu.SetActive(true);    
        LoadPauseMenu();
        
    }

    public void LoadTableMenu()
    {
        if (!table_menu.activeSelf) {
            table_menu.SetActive(true);
            preset_menu.SetActive(true);
            general_info.SetActive(false);
        } else {
            table_menu.SetActive(false);
            preset_menu.SetActive(false);
            general_info.SetActive(true);
        }
        
    }
    public void LoadDropdownMenu()
    {
        if (!preset_dropdown.activeSelf) {
            preset_dropdown.SetActive(true);
        } else {
            preset_dropdown.SetActive(false);
        }
    }

    public void LoadExplorationMenu()
    {
        SceneManager.LoadScene("ExplorationScene", LoadSceneMode.Single);
    }
    
    public void LoadMakeAMolecule() {
        SceneManager.LoadScene("MakeAMolecule", LoadSceneMode.Single);
    }

    public void LoadShootAMolecule()
    {
        SceneManager.LoadScene(4, LoadSceneMode.Single);
    }

    public void CameraToggleText() {
        orthographic = !orthographic;

        ortho.SetActive(orthographic);
        persp.SetActive(!orthographic);
    }

    public void LogicActive()
    {
        isLogic = !isLogic;
    }

     public void LoadReset() {
        GameObject molecule = MoleculeManager.GetMolecule().gameObject;
        
        Debug.Log(molecule.transform.childCount);
        for(int i = 0; i < molecule.transform.childCount; i++) {
            Destroy(molecule.transform.GetChild(i).gameObject);
        }

        Camera.GetComponent<creationUser>().Restart();
    }

    public void Return()
    {
        SceneManager.LoadScene("TitleScene", LoadSceneMode.Single);
    }
}
