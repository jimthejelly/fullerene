using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization.Json;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Linq.Expressions;
using TMPro;
using System.Diagnostics.Tracing;
using System;
using Core;
using Random = UnityEngine.Random;


// public static class Globals {
//     public static GameObject element;
// }
public class selectElement : MonoBehaviour
{
    public static string element = "6-Carbon";
    public TMP_Text txt;
    public TMP_Text txt_table;

    public string elementNumber;
    void Start() {
        // numberText.text = "Loaded";
    }

    public void OnClick() {
        element = elementNumber;
        txt.text = element;
        txt_table.text = element;
        // Debug.Log(element);
        // if we need to spawn the element
        if(MoleculeManager.GetMolecule().gameObject.transform.childCount == 0) {
            Element newElement = MoleculeUtil.CreateElementInstance(element);
            newElement.gameObject.name = element + " " + (int)Random.Range(0f, 10000f);
            MoleculeManager.GetMolecule().AddElement(null, newElement);
            // (clone.GetComponent<Elements>() as Elements).ShowLonePairs();
        }
    }
}