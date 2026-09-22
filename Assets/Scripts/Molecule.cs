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

    /// <summary> An internal set of the <see cref="Element"/>s in this <see cref="Molecule"/>. </summary>
    /// <remarks> This is redundant, but improves performance by reducing calls to GetComponentsInChildren(). </remarks>
    private readonly HashSet<Element> _elements = new();
    public IEnumerable<Element> GetElements() => _elements.AsEnumerable();
    
    /// <summary> An internal set of the <see cref="Bond"/>s in this <see cref="Molecule"/>. </summary>
    /// <remarks> This is redundant, but improves performance by reducing calls to GetComponentsInChildren(). </remarks>
    private readonly HashSet<Bonds> _bonds = new();
    public IEnumerable<Bonds> GetBonds() => _bonds.AsEnumerable();
    
    /// <summary> An internal set of the <see cref="LonePairs"/>s in this <see cref="Molecule"/>. </summary>
    /// <remarks> This is redundant, but improves performance by reducing calls to GetComponentsInChildren(). </remarks>
    private readonly HashSet<LonePairs> _lonePairs = new();
    public IEnumerable<LonePairs> GetLonePairs() => _lonePairs.AsEnumerable();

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
        Assert.IsFalse(_elements.Contains(element),
            "The molecule already contains the parameter 'element'");
        
        _elements.Add(element);

        foreach (LonePairs lonePair in element.GetComponentsInChildren<LonePairs>()) _lonePairs.Add(lonePair);

        // TEMPORARY CODE
        // TODO: refactor
        element.transform.SetParent(transform);

        if (parentElement is null) return;
        
        // Ensure that the parent element is in this molecule.
        Assert.IsTrue(_elements.Contains(parentElement),
            "Parameter 'parentElement' must be null or a child of this molecule");
        
        // Add bond between elements
        CreateBond(parentElement, element, 1);
        
        // also temporary
        // TODO: refactor
        ElementForce.MoveObjectToIdealPosition(this, element, parentElement.transform.position);
        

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
        if (_elements.Count == 1)
        {
            _elements.Remove(element);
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

        foreach (Bonds bonds in _bonds.ToList()) // call ToList() to avoid concurrent modification
        {
            if (largestGroup.Contains(bonds.child) && largestGroup.Contains(bonds.parent)
                && bonds.child != element && bonds.parent != element) continue;
            _bonds.Remove(bonds);
            Destroy(bonds.gameObject);

        }

        foreach (Element otherElement in _elements.Where(e => e != element).ToList()) // call ToList() again
        {
            if (largestGroup.Contains(otherElement)) continue;
            _elements.Remove(otherElement);
            Destroy(otherElement.gameObject);
            
        }

        _elements.Remove(element);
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
        foreach (Bonds bonds in _bonds)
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

        foreach (Bonds bond in _bonds)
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
        _bonds.Add(bond);
        bond.transform.SetParent(transform);
        bond.name = "Bond {" + elementA.name + ", " + elementB.name + "}";

    }


    void Update()
    {

        // Run the physics update many times so the molecule converges more quickly
        const int numSubSteps = 20;
        float subStepDeltaTime = Time.deltaTime / numSubSteps * 200;
        for (int i = 0; i < numSubSteps; i++)
        {

            // Calculate force vectors for all objects
            Dictionary<Element, Vector3> elementForceVectors = new();
            foreach (Element element in _elements)
                elementForceVectors[element] = ElementForce.CalculateElementForceVector(this, element);
            Dictionary<LonePairs, Vector3> lonePairForceVectors = new();
            foreach (LonePairs lonePair in _lonePairs)
                lonePairForceVectors[lonePair] = ElementForce.CalculateLonePairForceVector(this, lonePair);

            // Then, update positions for all objects based on new force vectors
            foreach (Element element in _elements)
                ElementForce.UpdateElementPosition(this, element, elementForceVectors[element], subStepDeltaTime);
            foreach (LonePairs lonePair in _lonePairs)
                ElementForce.UpdateLonePairPosition(this, lonePair, lonePairForceVectors[lonePair], subStepDeltaTime);
            foreach (Bonds bond in _bonds)
                ElementForce.UpdateBondPosition(this, bond, subStepDeltaTime);

        }

    }
    
}