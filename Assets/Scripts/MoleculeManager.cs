using Core;
using UnityEngine;

public static class MoleculeManager
{

    private static Molecule molecule;

    public static Molecule GetMolecule() => molecule;

    public static void Init(GameObject gameObject)
    {
        
        molecule = gameObject.AddComponent<Molecule>();
        
    }
    
    

}