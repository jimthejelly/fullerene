#nullable enable
using System.Linq;
using UnityEngine;

public static class ElementForce
{

    private const float FACTOR_ELEMENT_ELEMENT = 1.0f;
    private const float FACTOR_ELEMENT_LONEPAIR = 0.2f;
    private const float FACTOR_LONEPAIR_LONEPAIR = 0.2f;

    private static float LennardJonesPotential(float epsilon, float sigma, float r)
        => 4 * epsilon * (Mathf.Pow(sigma / r, 12) - Mathf.Pow(sigma / r, 6));

    private static float GetLJPotentialGradient(float epsilon, float sigma, float r)
    {
        // Approximate the gradient for now
        const float dR = 0.001f;
        float potentialAtP1 = LennardJonesPotential(epsilon, sigma, r);
        float potentialAtP2 = LennardJonesPotential(epsilon, sigma, r + dR);
        return (potentialAtP2 - potentialAtP1) / dR;
    }

    private static float MorsePotential(float D_e, float a, float r, float r_e)
        => D_e * Mathf.Pow(1 - Mathf.Exp(-a * (r - r_e)), 2);
    
    private static float GetMorsePotentialGradient(float D_e, float a, float r, float r_e)
    {
        // Approximate the gradient for now
        const float dR = 0.001f;
        float potentialAtP1 = MorsePotential(D_e, a, r, r_e);
        float potentialAtP2 = MorsePotential(D_e, a, r + dR, r_e);
        return (potentialAtP2 - potentialAtP1) / dR;
    }
    
    /// <summary>
    /// Sets <see cref="forceVector"/> to the force this <c> Element </c> will experience this frame
    /// </summary>
    public static Vector3 CalculateElementForceVector(Molecule molecule, Element element) {
        Vector3 forceVector = Vector3.zero;

        foreach (Element otherElement in molecule.gameObject.GetComponentsInChildren<Element>()
                     .Where(e => e != element))
        {
            Bonds? bond = molecule.GetBond(element, otherElement);
            if (bond)
            {
                // 'element' is bonded to 'otherElement'
                
                float r = Vector3.Distance(element.transform.position, otherElement.transform.position);
                float eps = Mathf.Sqrt(element.epsilon * otherElement.epsilon);
                
                float mass1 = element.protons + element.neutrons;
                float mass2 = element.protons + otherElement.neutrons;
                float reducedMass = mass1 * mass2 / (mass1 + mass2);
                float a = 0.1f * Mathf.Sqrt(reducedMass / 2 * eps);

                float force = -GetMorsePotentialGradient(eps, a, r, element.covalentRadius + otherElement.covalentRadius);
                
                Vector3 forceDirection = otherElement.transform.position - element.transform.position;
                forceDirection.Normalize();
                forceVector += forceDirection * force;
                
            }
            else
            {
                // 'element' is not bonded to 'otherElement'
                
                float r = Vector3.Distance(element.transform.position, otherElement.transform.position);
                float eps = Mathf.Sqrt(element.epsilon * otherElement.epsilon);
                float sig = (element.sigma + otherElement.sigma) / 2;

                float force = FACTOR_ELEMENT_ELEMENT * GetLJPotentialGradient(eps, sig, r);
                
                Vector3 forceDirection = otherElement.transform.position - element.transform.position;
                forceDirection.Normalize();
                forceVector += forceDirection * force;
                
            }
        }

        foreach (LonePairs lonePair in molecule.gameObject.GetComponentsInChildren<LonePairs>()
                     .Where(l => l.parent != element))
        {
            
            float r = Vector3.Distance(element.transform.position, lonePair.transform.position);
            float eps = Mathf.Sqrt(element.epsilon * lonePair.epsilon);
            float sig = (element.sigma + lonePair.sigma) / 2;

            float force = FACTOR_ELEMENT_LONEPAIR * GetLJPotentialGradient(eps, sig, r);

            Vector3 forceDirection = element.transform.position - lonePair.transform.position;
            forceDirection.Normalize();
            forceVector += forceDirection * force;
            
        }
        
        // Limit the magnitude of the force vector
        if (forceVector.magnitude > 20)
            forceVector = forceVector.normalized * 20;

        return forceVector;
        
    }
    
    /// <summary>
    /// Sets <see cref="forceVector"/> to the force this <c> Lone Pair </c> will experience this frame
    /// </summary>
    public static Vector3 CalculateLonePairForceVector(Molecule molecule, LonePairs lonePair) {
        Vector3 forceVector = Vector3.zero;
        
        foreach (Element element in molecule.gameObject.GetComponentsInChildren<Element>()
                     .Where(e => e != lonePair.parent))
        {
            
            float r = Vector3.Distance(lonePair.transform.position, element.transform.position);
            float eps = Mathf.Sqrt(lonePair.epsilon * element.epsilon);
            float sig = (lonePair.sigma + element.sigma) / 2;

            float force = FACTOR_ELEMENT_LONEPAIR * GetLJPotentialGradient(eps, sig, r);

            Vector3 forceDirection = element.transform.position - lonePair.transform.position;
            if (forceDirection.magnitude == 0) continue;
            forceDirection.Normalize();
            forceVector += forceDirection * force;
            
        }

        foreach (LonePairs otherLonePair in molecule.gameObject.GetComponentsInChildren<LonePairs>()
                     .Where(l => l != lonePair))
        {
            
            float r = Vector3.Distance(lonePair.transform.position, otherLonePair.transform.position);
            float eps = Mathf.Sqrt(lonePair.epsilon * otherLonePair.epsilon);
            float sig = (lonePair.sigma + otherLonePair.sigma) / 2;
            
            float force = FACTOR_LONEPAIR_LONEPAIR * -GetLJPotentialGradient(eps, sig, r);

            Vector3 forceDirection = otherLonePair.transform.position - lonePair.transform.position;
            if (forceDirection.magnitude == 0) continue;
            forceDirection.Normalize();
            forceVector += forceDirection * force;
            
        }
        
        // Limit the magnitude of the force vector
        if (forceVector.magnitude > 20)
            forceVector = forceVector.normalized * 20;

        return forceVector;
        
    }
    
    /// <summary>
    /// Updates the position of this <c> Element </c> based on its <see cref="forceVector"/> for this frame
    /// </summary>
    public static void UpdateElementPosition(Molecule molecule, Element element, Vector3 forceVector) {
        element.transform.position = Vector3.MoveTowards(element.transform.position,
            element.transform.position - forceVector, forceVector.magnitude * Time.deltaTime);
    }

    /// <summary>
    /// Updates the position of this <c> Lone Pair </c> based on its <see cref="forceVector"/> for this frame
    /// </summary>
    public static void UpdateLonePairPosition(Molecule molecule, LonePairs lonePair, Vector3 forceVector)
    {
        if (!lonePair.parent) return;
        lonePair.transform.position = Vector3.MoveTowards(lonePair.transform.position, lonePair.transform.position - forceVector, forceVector.magnitude * Time.deltaTime);
        if(Vector3.Distance(lonePair.transform.position, lonePair.parent.transform.position) > lonePair.parent.transform.localScale.x - 0.1f) {
            //Debug.Log(Vector3.Distance(transform.position, parent.transform.position) + " " + parent.transform.localScale.x);
            // Debug.Log(Vector3.Distance(lonePair.transform.position, lonePair.parent.transform.position) + " " + lonePair.parent.transform.localScale.x + " " + 
            //           Vector3.MoveTowards(lonePair.transform.position, lonePair.parent.transform.position,
            //               (Vector3.Distance(lonePair.transform.position, lonePair.parent.transform.position) + lonePair.parent.transform.localScale.x) * Time.deltaTime));
            lonePair.transform.position = Vector3.MoveTowards(lonePair.transform.position, lonePair.parent.transform.position,
                (Vector3.Distance(lonePair.transform.position, lonePair.parent.transform.position) + lonePair.parent.transform.localScale.x) * Time.deltaTime);
        }

        // making lone pair face atom
        lonePair.transform.LookAt(lonePair.parent.transform);
        lonePair.transform.Rotate(0, 90, 0);
    }
    
    

    /// <summary>
    /// Updates the position and length of this <c> Bond </c> based on the locations of <see cref="parent"/> and <see cref="child"/> this frame
    /// </summary>
    public static void UpdateBondPosition(Molecule molecule, Bonds bond)
    {
        if (!bond.child || !bond.parent) return;
        // setting bond position
        Vector3 parentPos = bond.parent.transform.position;
        Vector3 childPos = bond.child.transform.position;
        bond.transform.position = new Vector3((parentPos.x + childPos.x) / 2, (parentPos.y + childPos.y) / 2, (parentPos.z + childPos.z) / 2);

        // setting bond rotation
        bond.transform.LookAt(parentPos);
        bond.transform.Rotate(90, 0, 0);

        // setting bond length
        bond.transform.localScale = new Vector3(0.15f, Mathf.Sqrt(
            Mathf.Pow(parentPos.x - childPos.x, 2) + Mathf.Pow(parentPos.y - childPos.y, 2) + Mathf.Pow(parentPos.z - childPos.z, 2)) / 2, 0.15f);
    }
    
}