#nullable enable
using System.IO;
using Core;
using UnityEngine;

public static class CreationFunctions
{

    /// <summary> Tracks whether lone pairs are currently visible on the molecule. </summary>
    private static bool _lonePairsVisible;

    /// <summary> The currently selected object. Objects are selected when they are hovered over. </summary>
    private static GameObject? _selected;

    /// <summary> The "source" element when the user is in the middle of manually creating a bond. </summary>
    private static Element? _bondSource;

    /// <summary> Stores the color that the selected object had before it was selected.
    /// This is used to return the object to its original color when it is deselected. </summary>
    private static Color _selectedOriginalColor = Color.clear;

    /// <summary> The color that selected objects will become, to show that they are highlighted. </summary>
    private static readonly Color SELECTED_COLOR = new(1.75f, 1.75f, 1.75f, 1.0f);

    /// <summary> Saves the molecule to "molecule.cml". </summary>
    public static void Save()
    {
        MoleculeFileIO.SaveMolecule(new FileInfo("./Assets/Resources/molecule.cml"), MoleculeManager.GetMolecule());
    }

    /// <summary> Loads "molecule.cml" into the molecule. </summary>
    public static void Load()
    {
        MoleculeManager.GetMolecule().Clear();
        MoleculeFileIO.LoadMolecule(MoleculeManager.GetMolecule(), new FileInfo("./Assets/Resources/molecule.cml"));
    }

    /// <summary> Shows or hides lone pairs, depending on their previous visibility. </summary>
    public static void ToggleLonePairVisibility()
    {
        if (_lonePairsVisible)
            HideLonePairs();
        else
            ShowLonePairs();
    }

    /// <summary> Makes all lone pairs in the molecule visible. </summary>
    private static void ShowLonePairs() {
        Molecule molecule = MoleculeManager.GetMolecule();
        foreach(Transform item in molecule.transform) {
            if(item.tag.Equals("Lone Pair")) {
                item.gameObject.SetActive(true);
            }
        }
        _lonePairsVisible = true;
    }

    /// <summary> Makes all lone pairs in the molecule invisible. </summary>
    private static void HideLonePairs() {
        Molecule molecule = MoleculeManager.GetMolecule();
        foreach(Transform item in molecule.transform) {
            if(item.tag.Equals("Lone Pair")) {
                item.gameObject.SetActive(false);
            }
        }
        _lonePairsVisible = false;
    }
    
    /// <summary> Handles all the logic for manually creating a bond, including initiating and canceling the action.
    /// Called any time the user presses "B". </summary>
    public static void CreateBond()
    {

        Element selectedElement = null!;
        
        // If _selected is null, or if _selected is not an Element, return
        if (!_selected?.TryGetComponent(out selectedElement) ?? true) return;

        if (_bondSource)
        {

            if (selectedElement == _bondSource)
            {
                // Pressed 'B' on the bond source again; cancel the bond
                _bondSource = null;
            }
            else
            {
                // Create the bond between the bond source and the selected element
                Molecule molecule = MoleculeManager.GetMolecule();
                Bond? bond = molecule.GetBond(_bondSource, selectedElement);
                if (bond)
                {
                    molecule.DestroyBond(bond, false);
                }
                else
                {
                    molecule.CreateBond(_bondSource, selectedElement, 1);
                }
                _bondSource = null;
            }
            
        }
        else
        {
            // Starting to create the bond; set the bond source as the currently selected element
            _bondSource = selectedElement;
        }
        
    }

    /// <summary> Cycles the given bond's order by 1. (1 -> 2, 2 -> 3, 3 -> 1.) </summary>
    /// <param name="molecule"> The molecule containing the bond. </param>
    /// <param name="bond"> The bond to cycle. </param>
    public static void CycleBondOrder(Molecule molecule, Bond bond)
    {
        int previousBondOrder = bond.bondOrder;
        Element bondParent = bond.parent;
        Element bondChild = bond.child;
        molecule.DestroyBond(bond, true);
        int newBondOrder = previousBondOrder % 3 + 1; // bond order starts at 1, not 0
        molecule.CreateBond(bondParent, bondChild, newBondOrder);
    }
    
    /// <summary> Selects the given game object. Called every frame where the object is hovered over. </summary>
    /// <param name="gameObject"> The game object to select. </param>
    public static void Select(GameObject gameObject)
    {
        if (_selected == gameObject) return;
        if (_selected) Deselect();
        _selected = gameObject;
        if (_selected.TryGetComponent<Element>(out _))
        {
            _selectedOriginalColor = _selected.GetComponent<Renderer>().material.color;
            _selected.GetComponent<Renderer>().material.color = SELECTED_COLOR;
        }
        if (_selected.TryGetComponent<Bond>(out _))
        {
            _selectedOriginalColor = _selected.transform.GetChild(0).GetComponent<Renderer>().material.color;
            _selected.transform.GetChild(0).GetComponent<Renderer>().material.color = SELECTED_COLOR;
        }
    }

    /// <summary> Deselects the currently selected game object. </summary>
    public static void Deselect()
    {
        if (!_selected) return;
        if (_selected.TryGetComponent<Element>(out _))
        {
            _selected.GetComponent<Renderer>().material.color = _selectedOriginalColor;
        }
        if (_selected.TryGetComponent<Bond>(out _))
        {
            _selected.transform.GetChild(0).GetComponent<Renderer>().material.color = _selectedOriginalColor;
        }
        _selected = null;
        _selectedOriginalColor = Color.clear;
    }

}