public class VSEPR
{
        /// <summary>
    /// Moves the "children" of this <c> Element </c> to their proper VSEPR geometrical positions
    /// </summary>
    /// <remarks>
    /// NOTE: This does not currently work with cyclic molecules
    /// </remarks>
    /// <param name="offset">Ensures this <c> Element </c> will never try to move its parent</param>
    /*
    public void MoveChildren(int offset)
    {
        if (bondCount < 2)
        {
            return;
        }
        int bonds = bondCount + lonePairs;
        Debug.Log("bonds: " + bonds);
        if (bonds == 2)
        {
            neighbors[neighbors.Count() - 1].Item1.transform.RotateAround(transform.position, transform.forward, 180);
            neighbors[neighbors.Count() - 1].Item2.transform.RotateAround(transform.position, transform.forward, 180);
      
            Debug.Log("index: " + (1 - offset) + "   name: " + neighbors[1 - offset].Item2.name);
        }
        else if (bonds == 3)
        {
            if (gameObject == creationUser.head)
            {
                for (int i = 1; i < 3 - lonePairs; i++)
                {
                    neighbors[i - offset].Item1.transform.RotateAround(transform.position, transform.forward, 120 * i);
                    neighbors[i - offset].Item2.transform.RotateAround(transform.position, transform.forward, 120 * i);
                }
            }
            else
            {
                for (int i = 2; i < 4 - lonePairs; i++)
                {
                    neighbors[i - offset].Item1.transform.RotateAround(transform.position, transform.forward, 120 * (i - 1));
                    neighbors[i - offset].Item2.transform.RotateAround(transform.position, transform.forward, 120 * (i - 1));
                }
            }

        }
        else if (bonds == 4)
        {
            if (gameObject == creationUser.head)
            {
                for (int i = 1; i < 4 - lonePairs; i++)
                {
                    neighbors[i - offset].Item1.transform.RotateAround(transform.position, transform.forward, 120);
                    neighbors[i - offset].Item2.transform.RotateAround(transform.position, transform.forward, 120);

                    neighbors[i - offset].Item1.transform.RotateAround(transform.position, transform.up, 120 * i);
                    neighbors[i - offset].Item2.transform.RotateAround(transform.position, transform.up, 120 * i);

                }
            }
            else
            {
                for (int i = 1; i < 4 - lonePairs; i++)
                {
                    neighbors[i].Item1.transform.RotateAround(transform.position, transform.forward, 120);
                    neighbors[i].Item2.transform.RotateAround(transform.position, transform.forward, 120);

                    neighbors[i].Item1.transform.RotateAround(transform.position, transform.up, 120 * i);
                    neighbors[i].Item2.transform.RotateAround(transform.position, transform.up, 120 * i);

                }
            }
        }
        else if (bonds == 5)
        {
            if (gameObject == creationUser.head)
            {
                neighbors[1 - offset].Item1.transform.RotateAround(transform.position, transform.forward, 180);
                neighbors[1 - offset].Item2.transform.RotateAround(transform.position, transform.forward, 180);
                for (int i = 2; i < 5 - lonePairs; i++)
                {
                    neighbors[i - offset].Item1.transform.RotateAround(transform.position, transform.forward, 90);
                    neighbors[i - offset].Item2.transform.RotateAround(transform.position, transform.forward, 90);

                    neighbors[i - offset].Item1.transform.RotateAround(transform.position, transform.up, 120 * i);
                    neighbors[i - offset].Item2.transform.RotateAround(transform.position, transform.up, 120 * i);

                }
            }
            else
            {
                neighbors[1].Item1.transform.RotateAround(transform.position, transform.forward, 180);
                neighbors[1].Item2.transform.RotateAround(transform.position, transform.forward, 180);
                for (int i = 2; i < 5 - lonePairs; i++)
                {
                    neighbors[i].Item1.transform.RotateAround(transform.position, transform.forward, 90);
                    neighbors[i].Item2.transform.RotateAround(transform.position, transform.forward, 90);

                    neighbors[i].Item1.transform.RotateAround(transform.position, transform.up, 120 * i);
                    neighbors[i].Item2.transform.RotateAround(transform.position, transform.up, 120 * i);

                }
            }
        }
        else if (bonds == 6)
        {
            if (gameObject == creationUser.head)
            {
                neighbors[1 - offset].Item1.transform.RotateAround(transform.position, transform.forward, 180);
                neighbors[1 - offset].Item2.transform.RotateAround(transform.position, transform.forward, 180);
                for (int i = 2; i < 6 - lonePairs; i++)
                {
                    neighbors[i - offset].Item1.transform.RotateAround(transform.position, transform.forward, 90);
                    neighbors[i - offset].Item2.transform.RotateAround(transform.position, transform.forward, 90);

                    neighbors[i - offset].Item1.transform.RotateAround(transform.position, transform.up, 90 * i);
                    neighbors[i - offset].Item2.transform.RotateAround(transform.position, transform.up, 90 * i);
                }
                if (lonePairs == 2)
                { // fixing square planar geometry
                    neighbors[2].Item1.transform.RotateAround(transform.position, transform.up, 90);
                    neighbors[2].Item2.transform.RotateAround(transform.position, transform.up, 90);
                }
            }
            else
            {
                neighbors[1].Item1.transform.RotateAround(transform.position, transform.forward, 180);
                neighbors[1].Item2.transform.RotateAround(transform.position, transform.forward, 180);
                for (int i = 2; i < 6 - lonePairs; i++)
                {
                    neighbors[i].Item1.transform.RotateAround(transform.position, transform.forward, 90);
                    neighbors[i].Item2.transform.RotateAround(transform.position, transform.forward, 90);

                    neighbors[i].Item1.transform.RotateAround(transform.position, transform.up, 90 * i);
                    neighbors[i].Item2.transform.RotateAround(transform.position, transform.up, 90 * i);
                }
                if (lonePairs == 2)
                { // fixing square planar geometry
                    neighbors[3].Item1.transform.RotateAround(transform.position, transform.up, 90);
                    neighbors[3].Item2.transform.RotateAround(transform.position, transform.up, 90);
                }
            }
        }
        else if (bonds == 7)
        {
            if (gameObject == creationUser.head)
            {
                for (int i = 0; i < 6 - lonePairs; i++)
                {
                    neighbors[i].Item1.transform.RotateAround(transform.position, transform.forward, 72 * i);
                    neighbors[i].Item2.transform.RotateAround(transform.position, transform.forward, 72 * i);
                }
                if (lonePairs < 2)
                {
                    neighbors[5].Item1.transform.RotateAround(transform.position, transform.right, 90);
                    neighbors[5].Item2.transform.RotateAround(transform.position, transform.right, 90);
                    if (lonePairs < 1)
                    {
                        neighbors[6].Item1.transform.RotateAround(transform.position, transform.right, -90);
                        neighbors[6].Item2.transform.RotateAround(transform.position, transform.right, -90);
                    }
                }
            }
            else
            {
                for (int i = 1; i < 6 - lonePairs; i++)
                {
                    neighbors[i].Item1.transform.RotateAround(transform.position, transform.forward, 72 * i);
                    neighbors[i].Item2.transform.RotateAround(transform.position, transform.forward, 72 * i);
                }
                if (lonePairs < 2)
                {
                    neighbors[5].Item1.transform.RotateAround(transform.position, transform.right, 90);
                    neighbors[5].Item2.transform.RotateAround(transform.position, transform.right, 90);
                    if (lonePairs < 1)
                    {
                        neighbors[6].Item1.transform.RotateAround(transform.position, transform.right, -90);
                        neighbors[6].Item2.transform.RotateAround(transform.position, transform.right, -90);
                    }
                }
            }
        }
        else if (bonds == 8)
        {
            // TODO: should probably fix this, it's eyeballed without proper mathed-out angles (and also is only square antiprismal)
            // getting an axis for rotating things at a 60 degree offset from transform.right
            Vector3 newAxis = Vector3.RotateTowards(transform.right, transform.up, Mathf.PI / 6, 0);
            for (int i = 4; i < 8; i++)
            {
                neighbors[i].Item1.transform.RotateAround(transform.position, transform.forward, 60);
                neighbors[i].Item2.transform.RotateAround(transform.position, transform.forward, 60);

                neighbors[i].Item1.transform.RotateAround(transform.position, newAxis, 45);
                neighbors[i].Item2.transform.RotateAround(transform.position, newAxis, 45);
            }
            for (int i = 0; i < 8; i++)
            {
                neighbors[i].Item1.transform.RotateAround(transform.position, newAxis, 90 * i);
                neighbors[i].Item2.transform.RotateAround(transform.position, newAxis, 90 * i);
            }
        }
        else
        {
            // TODO: implement coordination numbers up to 16.
            // This is way unimportant right now given coordination numbers above 8 aren't possible with just valence electrons/lone pairs
        }
        // update hasBeenMoved so cyclic molecules don't infinite loop
        hasBeenMoved = true;
        // recursively move all grandchildren
        foreach (Tuple<GameObject, GameObject> bond in neighbors)
        {
            if (gameObject != creationUser.head && Equals(bond, neighbors[0]))
            {
                continue;
            }
            Elements childElement = bond.Item2.GetComponent<Elements>();
            if(!childElement.hasBeenMoved) {
                childElement.ResetChildPositions();
                childElement.MoveChildren(1);
            }
        }
    }
    
    /// <summary>
    /// Calculates the positions of the <see cref="LonePairs"/> of this atom and spawns them
    /// </summary>
    public void ShowLonePairs() {
        if(lonePairs == 0) {
            return;
        }
        // finding the position on the atom furthest from any bonds
        int count = 0;
        Vector3 lonePairCenter = Vector3.zero;
        Vector3 long1 = Vector3.zero;
        Vector3 long2 = Vector3.zero;
        Vector3 short1 = Vector3.positiveInfinity;
        Vector3 short2 = Vector3.negativeInfinity;

        // temporary
        HashSet<Elements> neighbors = MoleculeManager.GetMolecule().GetNeighbors(this);
        
        foreach(Elements item in neighbors) {
            lonePairCenter += item.transform.position;
            count++;
            foreach(Elements other in neighbors) {
                if(!Equals(item, other)) {
                    if(Vector3.Distance(item.transform.position, other.transform.position) > Vector3.Distance(long1, long2)) {
                        long1 = item.transform.position;
                        long2 = other.transform.position;
                    }
                    if(Vector3.Distance(item.transform.position, other.transform.position) < Vector3.Distance(short1, short2)) {
                        short1 = item.transform.position;
                        short2 = other.transform.position;
                    }
                }
            }
        }
        if(count > 0) {
            lonePairCenter /= count;
        }
        lonePairCenter = (transform.position - (lonePairCenter - transform.position));
        lonePairCenter = Vector3.Lerp(transform.position, lonePairCenter, (transform.localScale.x / 2 + 0.1f) / Vector3.Distance(transform.position, lonePairCenter));

        // finding which axis has the greatest distance between atoms
        Vector3 rotationAxis = long1 - long2;
        float lonePairAngle = Vector3.Angle(short1 - transform.position, short2 - transform.position);

        // if atom is solo, set an arbitrary axis for the lone pairs to rotate around
        if(neighbors.Count == 0) {
            rotationAxis = Vector3.up;
        }

        // if atom only has 1 bond, set the rotation axis to be in line with the bond
        if(neighbors.Count == 1) {
            rotationAxis = transform.position - lonePairCenter;
        }

        bool fullRadial = false; // determines if the lone pairs should spread evenly around the axis or if they will be constrained by the other atoms
        // setting the center point if lonePairCenter = center of atom
        // this currently only works if the molecular geometry is linear or planar, I don't know enough chemistry to know if that's okay
        if(Mathf.Abs(lonePairCenter.x) < 0.01f && Mathf.Abs(lonePairCenter.y) < 0.01f && Mathf.Abs(lonePairCenter.z) < 0.01f) {
            fullRadial = true;
            // setting an arbitrarily different value from the center if neighbors = 0
            Vector3 otherPosition = transform.position;
            otherPosition.x += 1;
            // setting an arbitrarily different value from a neighbor if neighbors = 2
            if(neighbors.Count == 2) {
                otherPosition = neighbors.First().transform.position;
                if(Mathf.Abs(otherPosition.x) < 0.01f) {
                    otherPosition.x += 1;
                }
                else if(Mathf.Abs(otherPosition.y) < 0.01f) {
                    otherPosition.y += 1;
                }
                else {
                    otherPosition.z += 1;
                }
            }
            else if(neighbors.Count > 2) {
                // if there are more than 2 neighbors there's guaranteed to be an atom not on the rotation axis
                // finding an atom not on the rotation axis
                foreach(Elements item in neighbors) {
                    if(item.transform.position != long1 && item.transform.position != long2) {
                        otherPosition = item.transform.position;
                    }
                }
            }
            otherPosition = Vector3.Cross(rotationAxis, transform.position - otherPosition);
            lonePairCenter = Vector3.Lerp(transform.position, otherPosition, (transform.localScale.x / 2 + 0.1f) / Vector3.Distance(transform.position, otherPosition));
        }

        if(neighbors.Count == 1) {
            // currently this is hard-coded, I'm not aware of a way to do this mathematically
            // also it only works for 3 or less lone pairs, I don't think atoms can have more and still bond but I might be wrong there
            if(lonePairs == 1)
            {

                MakeLonePair(lonePairCenter, rotationAxis, 0);
                
            }
            else if(lonePairs == 2) {
                // getting the actual axis of rotation
                Vector3 otherPosition = neighbors.First().transform.position;
                if(Mathf.Abs(otherPosition.x) < 0.01f) {
                    otherPosition.x += 1;
                }
                else if(Mathf.Abs(otherPosition.y) < 0.01f) {
                    otherPosition.y += 1;
                }
                else {
                    otherPosition.z += 1;
                }
                rotationAxis = Vector3.Cross(rotationAxis, transform.position - otherPosition);

                MakeLonePair(lonePairCenter, rotationAxis, 60);
                
                MakeLonePair(lonePairCenter, rotationAxis, -60);
                
            }
            else if(lonePairs == 3) {
                // getting the secondary axis of rotation
                Vector3 otherAxis = neighbors.First().transform.position;
                if(Mathf.Abs(otherAxis.x) < 0.01f) {
                    otherAxis.x += 1;
                }
                else if(Mathf.Abs(otherAxis.y) < 0.01f) {
                    otherAxis.y += 1;
                }
                else {
                    otherAxis.z += 1;
                }
                otherAxis = Vector3.Cross(rotationAxis, transform.position - otherAxis);

                for(int i = 0; i < 3; i++) {
                    
                    GameObject lonePair = MakeLonePair(lonePairCenter, rotationAxis, 0);
                    lonePair.transform.RotateAround(transform.position, otherAxis, 71);
                    lonePair.transform.RotateAround(transform.position, rotationAxis, 120 * i);
                    
                }
            }
            else {
                Debug.Log("More than 3 lone pairs!");
            }
        }
        else if(fullRadial) {
            for(int i = 0; i < lonePairs; i++) {
                
                MakeLonePair(lonePairCenter, rotationAxis, i * (360f / lonePairs));
                
            }
        }
        else {
            if(lonePairs % 2 == 0) { // this wouldn't work for even lone pair counts other than 2, but I don't believe those cases exist
                
                MakeLonePair(lonePairCenter, rotationAxis, lonePairAngle / 2);
                
                MakeLonePair(lonePairCenter, rotationAxis, -lonePairAngle / 2);
                
            }
            else {
                for(int i = 0; i < lonePairs; i++)
                {

                    float angle = ((i > lonePairs / 2) ? (i / 2f) : i) * lonePairAngle;
                    
                    MakeLonePair(lonePairCenter, rotationAxis, angle);
                    
                }
            }
        }
        
    }
    
    */

}