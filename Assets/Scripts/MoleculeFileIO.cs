using System.Collections.Generic;
using System.IO;
using System.Xml;
using Core;
using UnityEngine;

/// <summary>
/// Handles conversion between in-engine molecules and .cml files.
/// </summary>
public static class MoleculeFileIO
{
    
    // <Molecule>
    //      <Elements>
    //          <Element id="0" type="8" />
    //          <Element id="1" type="1" />
    //          <Element id="2" type="1" />
    //      </Elements>
    //      <Bonds>
    //          <Bond firstElement="0" secondElement="1" bondOrder="1" />
    //          <Bond firstElement="0" secondElement="2" bondOrder="1" />
    //      </Bonds>
    //      <LonePairs>
    //          <LonePair element="0" />
    //          <LonePair element="0" />
    //      </LonePairs>
    // </Molecule>

    /// <summary>
    /// Saves the given molecule to the given file.
    /// </summary>
    /// <param name="file"> The file to save the molecule to. </param>
    /// <param name="molecule"> The molecule to save. </param>
    public static void SaveMolecule(FileInfo file, Molecule molecule)
    {
        
        XmlWriter writer = XmlWriter.Create(file.ToString(), new XmlWriterSettings
            { NewLineOnAttributes = false, Indent = true, IndentChars = "\t", NewLineChars = "\n" });
        writer.WriteStartDocument();
        
        // Begin molecule
        writer.WriteStartElement("Molecule");
        
        // Begin elements
        writer.WriteStartElement("Elements");

        Dictionary<Element, int> elementIdMap = new();
        int nextFreeId = 0;

        foreach (Element element in molecule.GetElements())
        {
            elementIdMap[element] = nextFreeId++;
            writer.WriteStartElement("Element");
            writer.WriteAttributeString("id", elementIdMap[element].ToString());
            writer.WriteAttributeString("type", element.name[..element.name.IndexOf(' ')]);
            writer.WriteEndElement();
        }
        
        // End elements
        writer.WriteEndElement();
        
        // Begin bonds
        writer.WriteStartElement("Bonds");

        foreach (Bond bond in molecule.GetBonds())
        {
            writer.WriteStartElement("Bond");
            writer.WriteAttributeString("firstElement", elementIdMap[bond.parent].ToString());
            writer.WriteAttributeString("secondElement", elementIdMap[bond.child].ToString());
            writer.WriteAttributeString("bondOrder", bond.bondOrder.ToString());
            writer.WriteEndElement();
        }
        
        // End bonds
        writer.WriteEndElement();
        
        // Begin lone pairs
        writer.WriteStartElement("LonePairs");

        foreach (LonePair lonePair in molecule.GetLonePairs())
        {
            writer.WriteStartElement("LonePair");
            writer.WriteAttributeString("element", elementIdMap[lonePair.parent].ToString());
            writer.WriteEndElement();
        }
        
        // End lone pairs
        writer.WriteEndElement();
        
        // End molecule
        writer.WriteEndElement();

        writer.WriteEndDocument();
        writer.Close();
        
    }

    /// <summary>
    /// Loads a molecule from the given file.
    /// </summary>
    /// <param name="file"> The file to read from. </param>
    /// <returns> The newly created molecule. </returns>
    public static void LoadMolecule(FileInfo file)
    {

        Molecule molecule = MoleculeManager.GetMolecule();
        
        XmlTextReader reader = new XmlTextReader(file.ToString());

        Dictionary<int, Element> elementIdMap = new();
        
        while (reader.Read()) {
            
            if (reader.NodeType == XmlNodeType.Element) {

                if (reader.Name.Equals("Element"))
                {
                    int id = int.Parse(reader.GetAttribute("id"));
                    string type = reader.GetAttribute("type");
                    Element element = MoleculeUtil.CreateElementInstance(type);
                    elementIdMap[id] = element;
                    molecule.AddElement(null, element);
                    element.transform.position += new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f));
                }

                if (reader.Name.Equals("Bond"))
                {
                    int firstElement = int.Parse(reader.GetAttribute("firstElement"));
                    int secondElement = int.Parse(reader.GetAttribute("secondElement"));
                    int bondOrder = int.Parse(reader.GetAttribute("bondOrder"));
                    molecule.CreateBond(elementIdMap[firstElement], elementIdMap[secondElement], bondOrder);
                }
                
            }
            
        }
        reader.Close();

    }
    
}