using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class LonePairs : MonoBehaviour
{
    
    /// <summary> The <see cref="Element"/> this <c> Lone Pair </c> belongs to</summary>
    public Element parent;

    /// <summary> The epsilon value of this <c> Lone Pair </c> </summary>
    /// <remarks> Used for the Lennard Jones potential equation to approximate force interactions of atoms in the molecule
    /// <br></br> The Lennard Jones potential equation is not used for lone pairs, but until we find an equation that is correct this will do</remarks>
    public float sigma = 0.25f;
    
    /// <summary> The sigma value of this <c> Lone Pair </c> </summary>
    /// <remarks> Used for the Lennard Jones potential equation to approximate force interactions of atoms in the molecule
    /// <br></br> The Lennard Jones potential equation is not used for lone pairs, but until we find an equation that is correct this will do</remarks>
    public float epsilon = 2f;
    
}
