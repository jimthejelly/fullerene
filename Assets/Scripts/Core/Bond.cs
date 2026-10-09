using UnityEngine;

namespace Core
{
    public class Bond : MonoBehaviour
    {
        /// <summary> 1, 2, or 3 depending on if this <c> Bond </c> is a single, double, or triple bond respectively</summary>
        public int bondOrder;
        /// <summary> The parent <see cref="Element"/> of this <c> Bond </c></summary>
        public Element parent;
        /// <summary> The child <see cref="Element"/> of this <c> Bond </c></summary>
        public Element child;

        /// <summary>
        /// Start is called before the first frame update and initializes the materials of the bond
        /// </summary>
        void Start()
        {
            Material mat = Resources.Load<Material>("BondColor");
            Material invis = Resources.Load<Material>("Transparent");
            transform.GetComponent<MeshRenderer>().material = invis;
            foreach (Transform child in transform)
            {
                child.transform.GetComponent<Renderer>().material = mat; // This needs to loop for all children
            }
        }

        // Update is called once per frame
        void Update()
        {}

        /// <summary>
        /// Sets the parent and child <see cref="Element"/> this Bond connects
        /// </summary>
        /// <param name="p">The parent <see cref="Element"/> of this <c> Bond </c></param>
        /// <param name="c">The child <see cref="Element"/> of this <c> Bond </c></param>
        public void SetElements(Element p, Element c) {
            // Debug.Log("parent: " + p.name + "   child: " + c.name);
            parent = p;
            child = c;
        }

    }
}
