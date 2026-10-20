#nullable enable
using System.IO;
using Core;
using UnityEngine;

public static class CreationFunctions
{

    private static bool _lonePairsVisible;

    private static GameObject? _selected;

    private static Element? _bondSource;

    private static Color _selectedOriginalColor = Color.clear;

    private static readonly Color SELECTED_COLOR = new(1.75f, 1.75f, 1.75f, 1.0f);

    public static void Save()
    {
        MoleculeFileIO.SaveMolecule(new FileInfo("./Assets/Resources/molecule.cml"), MoleculeManager.GetMolecule());
    }

    public static void Load()
    {
        MoleculeManager.GetMolecule().Clear();
        MoleculeFileIO.LoadMolecule(MoleculeManager.GetMolecule(), new FileInfo("./Assets/Resources/molecule.cml"));
    }

    public static void ToggleLonePairVisibility()
    {
        if (_lonePairsVisible)
            HideLonePairs();
        else
            ShowLonePairs();
    }

    /// <summary>
    /// Makes all <see cref="LonePair"/> in the molecule visible
    /// </summary>
    private static void ShowLonePairs() {
        Molecule molecule = MoleculeManager.GetMolecule();
        foreach(Transform item in molecule.transform) {
            if(item.tag.Equals("Lone Pair")) {
                item.gameObject.SetActive(true);
            }
        }
        _lonePairsVisible = true;
    }

    /// <summary>
    /// Hides all <see cref="LonePair"/> in the molecule
    /// </summary>
    private static void HideLonePairs() {
        Molecule molecule = MoleculeManager.GetMolecule();
        foreach(Transform item in molecule.transform) {
            if(item.tag.Equals("Lone Pair")) {
                item.gameObject.SetActive(false);
            }
        }
        _lonePairsVisible = false;
    }

    public static void CreateBond()
    {

        Element? selectedElement = null;
        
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


    public static void CycleBondOrder(Molecule molecule, Bond bond)
    {
        int previousBondOrder = bond.bondOrder;
        Element bondParent = bond.parent;
        Element bondChild = bond.child;
        molecule.DestroyBond(bond, true);
        int newBondOrder = previousBondOrder % 3 + 1; // bond order starts at 1, not 0
        molecule.CreateBond(bondParent, bondChild, newBondOrder);
    }
    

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