using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class MoleculeUtil
{

    
    public static void ElementsBFS(Molecule molecule, Element element, ref HashSet<Element> results)
    {

        // If the element has already been searched, return early to avoid double-counting and infinite looping
        if (!results.Add(element)) return;

        // Recursively run BFS on each of this element's neighbors
        foreach (Element neighbor in molecule.GetNeighbors(element))
            ElementsBFS(molecule, neighbor, ref results);

    }


    public static Element CreateElementInstance(string elementType)
    {
        GameObject elementPrefab = AssetDatabase.LoadAssetAtPath("Assets/Elements/" + elementType + ".prefab", typeof(GameObject)) as GameObject;
        GameObject elementGameObject = Object.Instantiate(elementPrefab, Vector3.zero, Quaternion.identity);
        
        // Create lone pairs for element instance
        Element element = elementGameObject.GetComponent<Element>();
        for (int lonePairIndex = 0; lonePairIndex < element.defaultLonePairs; lonePairIndex++)
        {

            LonePairs lonePair = CreateLonePairInstance();

            lonePair.parent = element;
            lonePair.transform.SetParent(elementGameObject.transform);

            // making lone pair face the atom
            lonePair.transform.LookAt(elementGameObject.transform);
            lonePair.transform.Rotate(0, 90, 0);
            
            // temporary code to move the lone pair off of the origin
            lonePair.transform.Translate(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f));
            
            Debug.Log("made a lone pair");
            
        }
        
        return element;
    }
    

    private static LonePairs CreateLonePairInstance()
    {
        // spawning a lone pair
        GameObject obj = AssetDatabase.LoadAssetAtPath("Assets/Resources/LonePair.prefab", typeof(GameObject)) as GameObject;
        GameObject clone = Object.Instantiate(obj, Vector3.zero, Quaternion.identity);

        // setting the lone pair's parent element to this element
        return clone.GetComponent<LonePairs>();
    }


    public static Bonds CreateBondInstance()
    {
        GameObject cyl = AssetDatabase.LoadAssetAtPath("Assets/Resources/SingleBond.prefab", typeof(GameObject)) as GameObject;
        GameObject cylClone = Object.Instantiate(cyl, Vector3.zero, Quaternion.identity);
        // setting bond and element parameters
        cylClone.transform.localScale = new Vector3(0.15f, 10f / 2, 0.15f);
        // cylClone.gameObject.transform.SetParent(MoleculeManager.GetMolecule().gameObject.transform, true);
        return cylClone.GetComponent<Bonds>();
    }
    
}