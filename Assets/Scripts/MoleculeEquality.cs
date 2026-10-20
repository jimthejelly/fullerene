using System.Collections.Generic;
using System.Linq;
using Core;

public static class MoleculeEquality
{
    
    /// <returns> Whether the given molecules are equivalent. </returns>
    public static bool Equals(Molecule a, Molecule b)
    {
        List<Element> elementsA = a.GetElements().ToList();
        List<Element> elementsB = b.GetElements().ToList();
        if (elementsA.Count != elementsB.Count) return false; // trivially unequal and messes up the algorithm
        // Check molecule equality by showing that an isomorphism exists between the two molecules' elements.
        return TryCreateIsomorphism(a, b, new Dictionary<Element, Element>(), elementsA, elementsB);
    }

    /// <param name="a"> Molecule A. </param>
    /// <param name="b"> Molecule B. </param>
    /// <param name="map"> A pre-established map from elements in molecule A to elements in molecule B. </param>
    /// <param name="unmappedElementsA"> A list of remaining unmapped elements in molecule A. </param>
    /// <param name="unmappedElementsB"> A list of remaining unmapped elements in molecule B. </param>
    /// <returns> Whether a full isomorphism is possible between molecule A and molecule B. </returns>
    /// <remarks> Runs in O(n!), where n is the number of elements in each molecule. </remarks>
    private static bool TryCreateIsomorphism(Molecule a, Molecule b, Dictionary<Element, Element> map,
        List<Element> unmappedElementsA, List<Element> unmappedElementsB)
    {
        // TODO: optimize :)
        if (unmappedElementsA.Count == 0 && unmappedElementsB.Count == 0) return true;
        // Attempt to map each remaining element in A to each remaining element in B.
        foreach (Element unmappedA in unmappedElementsA)
        {
            foreach (Element unmappedB in unmappedElementsB)
            {
                
                // TODO: improve this element equality check
                if (unmappedA.protons != unmappedB.protons) continue;
                List<Element> neighborsA = a.GetNeighbors(unmappedA).ToList();
                List<Element> neighborsB = b.GetNeighbors(unmappedB).ToList();
                if (neighborsA.Any(e => map.ContainsKey(e) && !neighborsB.Contains(map[e]))) continue;
                
                // Recursively call this method with these two additional elements mapped.
                List<Element> newUnmappedElementsA = unmappedElementsA.Where(e => e != unmappedA).ToList();
                List<Element> newUnmappedElementsB = unmappedElementsB.Where(e => e != unmappedB).ToList();
                Dictionary<Element, Element> map2 = new(map) { [unmappedA] = unmappedB };
                if (TryCreateIsomorphism(a, b, map2, newUnmappedElementsA, newUnmappedElementsB)) return true;
                
            }
        }
        return false;
    }
        
}