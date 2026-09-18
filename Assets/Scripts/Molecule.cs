#nullable enable
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Assertions;

/// <summary>
/// Represents a molecule in the molecule builder.
/// Made up of <see cref="Element">Element</see>s and <see cref="Bonds">Bond</see>s.
/// </summary>
public class Molecule : MonoBehaviour
{

    /// <summary>
    /// Adds the given element to this molecule. This is done by attaching it to the given parent element.
    /// </summary>
    /// <param name="parentElement"> The pre-existing element to attach the new element to.
    /// Set this to null when adding the first element to the molecule. </param>
    /// <param name="element"> The new element to add. </param>
    public void AddElement(Element? parentElement, Element element)
    {
        
        Debug.Log("MOLECULE: Adding element \"" + element + "\" at parent element \"" + parentElement + "\"");

        // Ensure that the given element isn't already in this molecule.
        Assert.IsFalse(element.transform.IsChildOf(transform),
            "Parameter 'element' must not be a child of this molecule");

        // TEMPORARY CODE
        // TODO: remove
        element.transform.SetParent(transform);

        if (parentElement is null) return;
        
        // also temporary
        element.transform.position = parentElement.transform.position + new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f));
        
        // Ensure that the parent element is in this molecule.
        Assert.IsTrue(parentElement.transform.IsChildOf(transform),
            "Parameter 'parentElement' must be null or a child of this molecule");
        
        // Add bond between elements
        CreateBond(parentElement, element, 1);

    }
    
    /// <summary>
    /// Removes the given element from this molecule.
    /// </summary>
    /// <param name="element"> The element to remove. </param>
    public void RemoveElement(Element element)
    {
        
        Debug.Log("MOLECULE: Removing element " + element);

        // Ensure that the given element is in this molecule.
        Assert.IsTrue(element.transform.IsChildOf(transform),
            "Parameter 'element' must be a child of this molecule");
        
        // Edge case: If this is the only element, the regular deletion logic won't work, so we have to return early.
        if (GetComponentsInChildren<Element>().Length == 1)
        {
            Destroy(element.gameObject);
            return;
        }
        
        // It is possible that removing this element will split the molecule.
        //      (For example, removing the central Oxygen atom in a water molecule.)
        // Check for this situation before removing the element.
        HashSet<HashSet<Element>> separateGroups = new();

        foreach (Element neighbor in GetNeighbors(element))
        {

            if (!separateGroups.Any(group => group.Contains(neighbor)))
            {
                // Mark the element that we are going to remove as "already searched" by including it in this set.
                // This will cause the BFS algorithm to ignore it.
                HashSet<Element> excludedElements = new HashSet<Element> { element };
                MoleculeUtil.ElementsBFS(this, neighbor, ref excludedElements);
                separateGroups.Add(excludedElements);
            }

        }

        HashSet<Element> largestGroup = separateGroups.OrderBy(group => group.Count).Last();

        foreach (Bonds bonds in GetComponentsInChildren<Bonds>())
        {
            if (largestGroup.Contains(bonds.child) && largestGroup.Contains(bonds.parent)
                && bonds.child != element && bonds.parent != element) continue;
            Destroy(bonds.gameObject);

        }

        foreach (Element otherElement in GetComponentsInChildren<Element>()
                     .Where(e => e != element))
        {
            if (largestGroup.Contains(otherElement)) continue;
            Destroy(otherElement.gameObject);
            
        }

        Destroy(element.gameObject);

    }
    
    /// <summary>
    /// Finds all the neighbors of the given element.
    ///  (That is, all other elements in this molecule which are directly connected to the given element.)
    /// </summary>
    /// <param name="element"> The element to get the neighbors of. </param>
    /// <returns> A set of all neighbors of the given element. </returns>
    public HashSet<Element> GetNeighbors(Element element)
    {

        HashSet<Element> neighbors = new();
        
        // search through all bonds to find neighbors
        foreach (Bonds bonds in GetComponentsInChildren<Bonds>())
        {
            if (bonds.parent == element) neighbors.Add(bonds.child);
            if (bonds.child == element) neighbors.Add(bonds.parent);
        }

        return neighbors;

    }

    /// <summary>
    /// Finds and returns a bond between the given two elements.
    /// </summary>
    /// <param name="elementA"> The first element in the bond. </param>
    /// <param name="elementB"> The second element in the bond. </param>
    /// <returns> A bond object between the two elements, or <c>null</c> if no such bond exists. </returns>
    public Bonds? GetBond(Element elementA, Element elementB)
    {

        foreach (Bonds bond in GetComponentsInChildren<Bonds>())
        {
            if ((bond.parent == elementA && bond.child == elementB)
             || (bond.parent == elementB && bond.child == elementA))
            {
                return bond;
            }
        }

        return null;

    }

    
    
    public void CreateBond(Element elementA, Element elementB, int bondOrder)
    {
        
        // Create the bond object
        // TODO: use parameter bondOrder
        Bonds bond = MoleculeUtil.CreateBondInstance();
        
        bond.SetElements(elementA, elementB);
        bond.transform.SetParent(transform);
        bond.name = "Bond {" + elementA.name + ", " + elementB.name + "}";

    }


    void Update()
    {

        // Run the physics update many times so the molecule converges more quickly
        for (int i = 0; i < 20; i++)
        {

            // Calculate force vectors for all objects
            Dictionary<Element, Vector3> elementForceVectors = new();
            foreach (Element element in GetComponentsInChildren<Element>())
                elementForceVectors[element] = ElementForce.CalculateElementForceVector(this, element);
            Dictionary<LonePairs, Vector3> lonePairForceVectors = new();
            foreach (LonePairs lonePair in GetComponentsInChildren<LonePairs>())
                lonePairForceVectors[lonePair] = ElementForce.CalculateLonePairForceVector(this, lonePair);

            // Then, update positions for all objects based on new force vectors
            foreach (Element element in GetComponentsInChildren<Element>())
                ElementForce.UpdateElementPosition(this, element, elementForceVectors[element]);
            foreach (LonePairs lonePair in GetComponentsInChildren<LonePairs>())
                ElementForce.UpdateLonePairPosition(this, lonePair, lonePairForceVectors[lonePair]);
            foreach (Bonds bond in GetComponentsInChildren<Bonds>())
                ElementForce.UpdateBondPosition(this, bond);

        }

    }
    
}