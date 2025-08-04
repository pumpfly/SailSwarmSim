using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GroupOptionsList : MonoBehaviour
{
    TMP_Dropdown.OptionData newDropDownData;
    // This class exist, so every boat has access to the same list.
    public List<TMP_Dropdown.OptionData> DropDownGroupOptions = new List<TMP_Dropdown.OptionData>();

    private void Start()
    {
        CreateDefaultGroup();
    }

    public void CreateDefaultGroup()
    {
        newDropDownData = new TMP_Dropdown.OptionData();
        newDropDownData.text = "Group " + 0; //The defaul group
        DropDownGroupOptions.Add(newDropDownData);
    }

}
