#nullable enable
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Assertions;

namespace Core
{
    /// <summary>
    /// Represents a molecule in the molecule builder.
    /// Consists of <see cref="Element"/>, <see cref="Bond"/>, and <see cref="LonePair"/> objects.
    /// </summary>
    public class Molecule : MonoBehaviour
    {

        /// <summary> An internal set of the <see cref="Element"/> objects in this Molecule. </summary>
        /// <remarks> This is redundant, but improves performance by reducing calls to GetComponentsInChildren(). </remarks>
        private readonly HashSet<Element> _elements = new();
        /// <returns> A read-only enumeration over this Molecule's <see cref="Element"/> objects. </returns>
        public IEnumerable<Element> GetElements() => _elements.AsEnumerable();
    
        /// <summary> An internal set of the <see cref="Bond"/> objects in this Molecule. </summary>
        /// <remarks> This is redundant, but improves performance by reducing calls to GetComponentsInChildren(). </remarks>
        private readonly HashSet<Bond> _bonds = new();
        /// <returns> A read-only enumeration over this Molecule's <see cref="Bond"/> objects. </returns>
        public IEnumerable<Bond> GetBonds() => _bonds.AsEnumerable();
    
        /// <summary> An internal set of the <see cref="LonePair"/> objects in this Molecule. </summary>
        /// <remarks> This is redundant, but improves performance by reducing calls to GetComponentsInChildren(). </remarks>
        private readonly HashSet<LonePair> _lonePairs = new();
        /// <returns> A read-only enumeration over this Molecule's <see cref="LonePair"/> objects. </returns>
        public IEnumerable<LonePair> GetLonePairs() => _lonePairs.AsEnumerable();

        /// <summary> Adds the given element to this molecule. </summary>
        /// <param name="parentElement"> The pre-existing element to attach the new element to.
        /// Set this to <c>null</c> when adding the first element to the molecule. </param>
        /// <param name="element"> The new element to add. </param>
        public void AddElement(Element? parentElement, Element element)
        {
        
            // Ensure that the given element isn't already in this molecule.
            Assert.IsFalse(_elements.Contains(element),
                "The molecule already contains the parameter 'element'");
        
            _elements.Add(element);
            element.transform.SetParent(transform);
        
            for (int lonePairIndex = 0; lonePairIndex < element.defaultLonePairs; lonePairIndex++)
            {
                LonePair lonePair = MoleculeUtil.CreateLonePairInstance(element);
                _lonePairs.Add(lonePair);
            }

            if (parentElement is null) return;
        
            // Ensure that the parent element is in this molecule.
            Assert.IsTrue(_elements.Contains(parentElement),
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
        
            // Debug.Log("MOLECULE: Removing element " + element);

            // Ensure that the given element is in this molecule.
            Assert.IsTrue(element.transform.IsChildOf(transform),
                "Parameter 'element' must be a child of this molecule");
        
            // Edge case: If this is the only element, the regular deletion logic won't work, so we have to return early.
            if (_elements.Count == 1)
            {
                DestroyElement(element);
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
                    MoleculeUtil.ElementsBFS(this, neighbor, ref excludedElements, new HashSet<Bond>());
                    separateGroups.Add(excludedElements);
                }

            }

            HashSet<Element> largestGroup = separateGroups.OrderBy(group => group.Count).Last();

            foreach (Bond bond in _bonds.ToList()) // call ToList() to avoid concurrent modification
            {
                if (largestGroup.Contains(bond.child) && largestGroup.Contains(bond.parent)
                                                      && bond.child != element && bond.parent != element) continue;
                _bonds.Remove(bond);
                Destroy(bond.gameObject);

            }

            foreach (Element otherElement in _elements.Where(e => e != element).ToList()) // call ToList() again
            {
                if (largestGroup.Contains(otherElement)) continue;
                DestroyElement(otherElement);
            
            }

            DestroyElement(element);

        }

        private void DestroyElement(Element element)
        {
            foreach (LonePair lonePair in _lonePairs.Where(l => l.parent == element).ToList())
            {
                Destroy(lonePair.gameObject);
                _lonePairs.Remove(lonePair);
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
            foreach (Bond bond in _bonds)
            {
                if (bond.parent == element) neighbors.Add(bond.child);
                if (bond.child == element) neighbors.Add(bond.parent);
            }

            return neighbors;

        }

        /// <summary>
        /// Finds and returns a bond between the given two elements.
        /// </summary>
        /// <param name="elementA"> The first element in the bond. </param>
        /// <param name="elementB"> The second element in the bond. </param>
        /// <returns> A bond object between the two elements, or <c>null</c> if no such bond exists. </returns>
        public Bond? GetBond(Element elementA, Element elementB)
        {

            foreach (Bond bond in _bonds)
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
            Bond bond = MoleculeUtil.CreateBondInstance(bondOrder);
        
            bond.SetElements(elementA, elementB);
            _bonds.Add(bond);
            bond.transform.SetParent(transform);
            bond.name = "Bond {" + elementA.name + ", " + elementB.name + "}";

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="elementA"></param>
        /// <param name="elementB"></param>
        public void DestroyBond(Bond bond, bool alwaysDestroy)
        {
            if (!alwaysDestroy && MoleculeUtil.IsLoadBearingBond(this, bond)) return;
            _bonds.Remove(bond);
            Destroy(bond.gameObject);
        }

        public void Clear()
        {

            foreach (Bond bond in _bonds) Destroy(bond.gameObject);
            _bonds.Clear();

            foreach (LonePair lonePair in _lonePairs) Destroy(lonePair.gameObject);
            _lonePairs.Clear();

            foreach (Element element in _elements) Destroy(element.gameObject);
            _elements.Clear();
        
        }


        void Update()
        {

            // Run the physics update many times so the molecule converges more quickly
            const int numSubSteps = 40;
            float subStepDeltaTime = Time.deltaTime / numSubSteps * 400;
            for (int i = 0; i < numSubSteps; i++)
            {

                // Calculate force vectors for all objects
                Dictionary<Element, Vector3> elementForceVectors = new();
                foreach (Element element in _elements)
                    elementForceVectors[element] = ElementForce.CalculateElementForceVector(this, element);
                Dictionary<LonePair, Vector3> lonePairForceVectors = new();
                foreach (LonePair lonePair in _lonePairs)
                    lonePairForceVectors[lonePair] = ElementForce.CalculateLonePairForceVector(this, lonePair);

                // Then, update positions for all objects based on new force vectors
                foreach (Element element in _elements)
                    ElementForce.UpdateElementPosition(this, element, elementForceVectors[element], subStepDeltaTime);
                foreach (LonePair lonePair in _lonePairs)
                    ElementForce.UpdateLonePairPosition(this, lonePair, lonePairForceVectors[lonePair], subStepDeltaTime);
                foreach (Bond bond in _bonds)
                    ElementForce.UpdateBondPosition(this, bond, subStepDeltaTime);

            }

            if (_elements.Count > 0)
            {

                Vector3 totalPosition = Vector3.zero;
                foreach (Element element in _elements) totalPosition += element.transform.position;
                Vector3 averagePosition = totalPosition / _elements.Count;
                foreach (Element element in _elements) element.transform.position -= averagePosition;

            }

        }
    
    }
}