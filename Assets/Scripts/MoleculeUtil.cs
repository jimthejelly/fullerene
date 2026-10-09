using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

public static class MoleculeUtil
{

    
    public static void ElementsBFS(Molecule molecule, Element element, ref HashSet<Element> results, HashSet<Bond> excludedBonds)
    {

        // If the element has already been searched, return early to avoid double-counting and infinite looping
        if (!results.Add(element)) return;

        // Recursively run BFS on each of this element's neighbors
        foreach (Element neighbor in molecule.GetNeighbors(element))
        {
            if (excludedBonds.Any(b => (b.child == element && b.parent == neighbor) || (b.child == neighbor && b.parent == element))) continue;
            ElementsBFS(molecule, neighbor, ref results, excludedBonds);
        }

    }


    public static Element CreateElementInstance(string elementType)
    {
        GameObject elementPrefab = AssetDatabase.LoadAssetAtPath("Assets/Elements/" + elementType + ".prefab", typeof(GameObject)) as GameObject;
        GameObject elementGameObject = Object.Instantiate(elementPrefab, Vector3.zero, Quaternion.identity);
        
        return elementGameObject.GetComponent<Element>();
        
    }
    

    public static LonePair CreateLonePairInstance(Element parentElement)
    {
        // spawning a lone pair
        GameObject obj = AssetDatabase.LoadAssetAtPath("Assets/Resources/LonePair.prefab", typeof(GameObject)) as GameObject;
        GameObject clone = Object.Instantiate(obj, Vector3.zero, Quaternion.identity);
        
        LonePair lonePair = clone.GetComponent<LonePair>();
        
        // setting the lone pair's parent element to this element
        lonePair.parent = parentElement;
        lonePair.transform.SetParent(parentElement.transform);

        // making lone pair face the atom
        lonePair.transform.LookAt(parentElement.transform);
        lonePair.transform.Rotate(0, 90, 0);
            
        // temporary code to move the lone pair off of the origin
        lonePair.transform.Translate(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f));

        return lonePair;
    }


    public static Bond CreateBondInstance(int bondOrder)
    {

        string bondPrefabName = bondOrder switch
        {
            1 => "SingleBond",
            2 => "DoubleBond",
            3 => "TripleBond",
            _ => throw new ArgumentException("Parameter 'bondOrder' must be between 1 and 3 inclusive; given value " + bondOrder)
        };
        
        GameObject cyl = AssetDatabase.LoadAssetAtPath("Assets/Resources/" + bondPrefabName + ".prefab", typeof(GameObject)) as GameObject;
        GameObject cylClone = Object.Instantiate(cyl, Vector3.zero, Quaternion.identity);
        // setting bond and element parameters
        cylClone.transform.localScale = new Vector3(0.15f, 10f / 2, 0.15f);
        // cylClone.gameObject.transform.SetParent(MoleculeManager.GetMolecule().gameObject.transform, true);
        return cylClone.GetComponent<Bond>();
    }


    /// <summary>
    /// Checks whether removing this bond would split the molecule in half
    /// </summary>
    /// <param name="molecule"></param>
    /// <param name="bond"></param>
    /// <returns></returns>
    public static bool IsLoadBearingBond(Molecule molecule, Bond bond)
    {
        HashSet<Element> elements = new HashSet<Element>();
        ElementsBFS(molecule, bond.parent, ref elements, new HashSet<Bond> { bond });
        return !elements.Contains(bond.child);
    }
    
    public static bool CanElementBondMore(Molecule molecule, Element element)
    {
        int numBonds = molecule.GetNeighbors(element).Count; // TODO: account for double and triple bonds
        // TODO: account for expanded octet
        return element.bondingElectrons > numBonds;
    }
    
}