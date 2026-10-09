using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Core
{
    /// <summary>
    /// Class for representing the internal data of an atom in the main molecule
    /// </summary>
    public class Element : MonoBehaviour
    {
    
        /// <summary> The number of electrons in this <c>Element</c> </summary>
        public int electrons;
        /// <summary> The number of protons in this <c>Element</c> </summary>
        public int protons;
        /// <summary> The number of neutrons in this <c>Element</c> </summary>
        /// <remarks> Will be useful when isotopes come into the mix, currently unused </remarks>
        public int neutrons;
    
        /// <summary> The number of <see cref="LonePair"/> this <c>Element</c> started with </summary>
        public int defaultLonePairs;
        /// <summary> The number of <see cref="LonePair"/> this <c>Element</c> currently has </summary>
        public int lonePairs;
        /// <summary> The number of bonding electrons in this <c>Element</c> </summary>
        public int bondingElectrons;
        /// <summary> Whether or not this <c>Element</c> can expand its octet </summary>
        public bool expandedOctet;

        /// <summary> The covalent radius of this <c>Element</c> </summary>
        public float covalentRadius;
        /// <summary> The epsilon value of this <c>Element</c> </summary>
        /// <remarks> Used for the Lennard Jones potential equation to approximate force interactions of atoms in the molecule </remarks>
        public float epsilon;
        /// <summary> The sigma value of this <c>Element</c> </summary>
        /// <remarks> Used for the Lennard Jones potential equation to approximate force interactions of atoms in the molecule </remarks>
        public float sigma;

        /// <summary>
        /// Start is called before the first frame update and initializes the material of the Element
        /// </summary>
        void Start()
        {
            // Set this element's material based on its atomic number.
            string materialName = GameObject.Find("moleculeBody")
                .GetComponent<creationMenu>().GetElementMaterial(protons);
            transform.GetComponent<Renderer>().material =
                Resources.Load<Material>("Materials/" + materialName);
        }

        /// <summary>
        /// Retrieves the element prefab with the given atomic number.
        /// </summary>
        /// <param name="atomicNumber"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static Element GetElementPrefab(int atomicNumber)
        {
        
            foreach (string prefabPath in Directory.EnumerateFiles("Assets/Elements")
                         .Where(prefabPath => prefabPath.EndsWith(".prefab")))
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                Element element = prefab.GetComponent<Element>();
                if (!element) continue;
                if (element.protons == atomicNumber)
                    return element;
            }
            throw new ArgumentException("No element prefab found for \"" + atomicNumber + "\"");
        
        }
    
    }

    /// <summary>
    /// An enum that converts atomic number to atomic symbol (i.e. 1 = H, 2 = He, etc.)
    /// </summary>
    public enum ElementSymbols {
        H=1, He,
        Li, Be, B, C, N, O, F, Ne,
        Na, Mg, Al, Si, P, S, Cl, Ar,
        K, Ca, Sc, Ti, V, Cr, Mn, Fe, Co, Ni, Cu, Zn, Ga, Ge, As, Se, Br, Kr,
        Rb, Sr, Y, Zr, Nb, Mo, Tc, Ru, Rh, Pd, Ag, Cd, Id, Sn, Sb, Te, I, Xe,
        Cs, Ba, La, Ce, Pr, Nd, Pm, Sm, Eu, Gd, Tb, Dy, Ho, Er, Tm, Yb, Lu, Hf, Ta, W, Re, Os, Ir, Pt, Au, Hg, Tl, Pb, Bi, Po, At, Rn,
        Fr, Ra, Ac, Th, Pa, U, Np, Pu, Am, Cm, Bk, Cf, Es, Fm, Md, No, Lr, Rf, Db, Sg, Bh, Hs, Mt, Ds, Rg, Cn, Nh, Fl, Mc, Lv, Ts, Og
    }
}