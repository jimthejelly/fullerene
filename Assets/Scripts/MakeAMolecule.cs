using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using TMPro;
using UnityEngine.SceneManagement;
using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Core;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

public class makeAMolecule : MonoBehaviour
{
    public TMP_Text myText;
    private Scene scene;

    private String formula;

    private int correctMols;

    private int currMol;

    private GameObject currentMol;

    private Element currMolRep;

    private Molecule reference;

    // private int[] usedMols = new int[100]; meant to store which molecules have been prompted before, but maybe unnecessary?

    // Start is called before the first frame update
    void Start()
    {
        myText.color = Color.black;
        GameObject temp = Instantiate(MoleculeManager.GetMolecule().gameObject);
        reference = temp.GetComponent<Molecule>();
        reference.gameObject.SetActive(false);
        List<string> moleculeTemplates = Directory.EnumerateFiles("Assets/Resources/MoleculeTemplates").Where(s => !s.EndsWith(".meta")).ToList();
        string moleculeTemplate = moleculeTemplates[Random.Range(0, moleculeTemplates.Count)];
        Debug.Log(moleculeTemplate);
        MoleculeFileIO.LoadMolecule(reference, new FileInfo(moleculeTemplate));
        correctMols = 0;

        myText.text = new FileInfo(moleculeTemplate).Name[..^4];
        // CreateCheckButton();
    }

    // Update is called once per frame
    void Update()
    {
        scene = SceneManager.GetActiveScene();
        if(scene.name == "MakeAMolecule") {
            myText.color = Color.white;
        } else {
            myText.color = Color.black;
        }

        GameObject molecule = MoleculeManager.GetMolecule().gameObject;
        GameObject currentMol = molecule;
        if(creationMenu.molMini == true) {
            myText.color = Color.white;
        } else {
            // myText.color = Color.black;
        }
    }
    
    private String GrabMolecule(String filename) {
        System.Random gen = new System.Random();
        currMol = gen.Next(0, 100);
        String line = "";
        var openFile = new System.IO.StreamReader(filename);
        for (int i = 0; i < currMol; i++)
        {
            line = openFile.ReadLine();
            if (line == null)
                break; // there are less than 15 lines in the file
        }
        return line;
    }

    private void NewMol()
    {
        String fullLine = GrabMolecule("Assets/Resources/MakeAMolecule.txt");
        int index = fullLine.IndexOf(':');
        String displayLine = fullLine.Substring(0, index);
        formula = fullLine.Substring(index, fullLine.Length - index);
        currMolRep = BuildMol(formula);

        myText.text = displayLine;
    }

    // creates a button to check if the molecule is correct(called at Start())
    private void CreateCheckButton()
    {
        // Handles.BeginGUI();
        if (GUILayout.Button("Check"))
        {
            if (MolIsCorrect(MoleculeManager.GetMolecule())) // cannot currently return true;
            {
                //ShowCorrect();
                NewMol();
                correctMols += 1;
            }
        }
        // Handles.EndGUI();
    }

    private void OnGUI()
    {
        CreateCheckButton();
    }

    // Changes the screen to show that what was created was correct
    private void ShowCorrect(){
        // Todo
        
    }

    // builds the hidden molecule that the checked molecule will compare against (NOT CURRENTLY WORKING)
    private Element BuildMol(String molName)
    {
        Element root = new Element();

        return root;
    }

    // Helper function that tries all starting points
    private bool MolIsCorrect(Molecule molecule)
    {
        return MoleculeEquality.Equals(molecule, reference);
    }
    // Loops through the children from the root
    private bool ChildrenAreCorrect(Element root0, Element root1, HashSet<Element> alreadyChecked){

        // TODO: reimplement this function
        /*
        ElementsComparer EC = new ElementsComparer();
        if (!EC.Equals(root0, root1) || root0.GetComponents<Elements>().Length != root1.GetComponents<Elements>().Length) return false;

        HashSet<Elements> bAlreadyChecked = new HashSet<Elements>();
        foreach (Elements root in root0.GetComponents<Elements>())
        {
            bool couldMatch = false;
            foreach (Elements root2 in root0.GetComponents<Elements>())
            {
                if (!ElementSetContains(bAlreadyChecked, root2)) continue;
                alreadyChecked.Add(root);
                if (ChildrenAreCorrect(root, root2, alreadyChecked))
                {
                    bAlreadyChecked.Add(root2);
                    couldMatch = true;
                    break;
                }
            }
            if (!couldMatch) return false;
        }
        */
        return true;
    }

    private bool ElementSetContains(HashSet<Element> set, Element element)
    {
        // TODO: reimplement this function
        /*
        ElementsComparer EC = new ElementsComparer();
        bool allEqual = false;
        foreach (Elements x in set)
        { 
            if (EC.Equals(x, element) == true) {
                allEqual = true;
            }
            
        } 
        return allEqual;
        */
        return true;
    }
}
