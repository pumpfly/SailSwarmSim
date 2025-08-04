using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GroupController : MonoBehaviour
{
    // The actual groups
    public SortedDictionary<int, FlowField>Groups = new(); // stores the groupkey and the respective flowfield
    public int groupKey = 0;
    FlowField flowfield = null; // placeholder flowfield

    // The list of options in the dropp down menu:
    public GroupOptionsList options;

    public TMP_Dropdown dropdownGroupMenu;
    public TMP_Dropdown deleteDropDownMenu;
    TMP_Dropdown.OptionData newDropDownData;

    public GameObject BoatlistGameObject; // The parent of all UI boat Reps
    public Transform BoatUIRep; 
    public UIRep uiRep; // For accessing GetBoatID()

    private void Start()
    {
        dropdownGroupMenu = GetComponent<TMP_Dropdown>();
        dropdownGroupMenu.ClearOptions();
        dropdownGroupMenu.AddOptions(options.DropDownGroupOptions);

        transform.GetChild(0).GetComponent<TMP_Text>().color = Color.white;
    }

    public void CreateGroup()
    {
        if(Groups.Count <= 25)
        {
            groupKey++;
            deleteDropDownMenu.ClearOptions();
            Groups.Add(groupKey, flowfield); //Adding to the group dictionary with a placeholder flowfield

            newDropDownData = new TMP_Dropdown.OptionData();
            newDropDownData.text = "Group " + groupKey;

            options.DropDownGroupOptions.Add(newDropDownData); // Adding the new Group to the main Dropdownmenu list

            for (int i = 0; i < BoatlistGameObject.transform.childCount; i++) //Now apply the changed dropdownmenu to all the boats
            {
                Transform child = BoatlistGameObject.transform.GetChild(i);
                Transform dropDownGameObject = child.Find("Dropdown");
                var boatUIDropDownMenu = dropDownGameObject.GetComponent<TMP_Dropdown>();

                var val = boatUIDropDownMenu.value;
                boatUIDropDownMenu.ClearOptions();
                boatUIDropDownMenu.AddOptions(options.DropDownGroupOptions);
                boatUIDropDownMenu.value = val;
            }

            deleteDropDownMenu.AddOptions(options.DropDownGroupOptions);
        }
        
    }

    public void DeleteGroupByValue() //only being called by the delet group dropdown menu
    {
        DeleteGroup(deleteDropDownMenu.value);
    }

    public void DeleteGroup(int deletedGroupKey)
    {
        FlowFieldController.Instance.RemoveFlowField(Groups[GetGroupKey(deletedGroupKey)]); // the flowfield that belonged to the deleted group will be removed
        // Now the boats that where previously in the deleted group are homeless, therefore they will be put inside the default group: group 0

        int boatindex = 1;
        Vector3 newTarget = Vector3.zero;
        while(boatindex < BoatController.Instance.boatList.Count-1)
        {
            if (BoatController.Instance.boatList[boatindex].groupKey == 0)
            {
                newTarget = BoatController.Instance.boatList[boatindex].goal;
                break;
            }
            boatindex++;
        }
        Groups.Remove(GetGroupKey(deletedGroupKey)); // the actual group gets deleted

        // deletDropDownMenu.value gives the index of the option in the dropdown list, which is why we need deletDropDownMenu.value here
        // instead of the group key, because the option itself is getting deleted in this line.
        options.DropDownGroupOptions.RemoveAt(deletedGroupKey); 

        for (int i = 0; i < BoatlistGameObject.transform.childCount; i++) //Now apply the changed dropdownmenu to all the boats
        {
            Transform child = BoatlistGameObject.transform.GetChild(i);
            var dropDownGameObject = child.Find("Dropdown");
            var tmpDropDown = dropDownGameObject.GetComponent<TMP_Dropdown>();
            tmpDropDown.ClearOptions();
            tmpDropDown.AddOptions(options.DropDownGroupOptions);

            dropDownGameObject.GetChild(0).GetComponent<TMP_Text>().color = Color.white;
        }
        deleteDropDownMenu.ClearOptions();  // The Delet Dropdown menu has to be updated with a new option list as well, where the deleted group is missing
        deleteDropDownMenu.AddOptions(options.DropDownGroupOptions);

        foreach ((var _, Boat boat) in BoatController.Instance.boatList)
        {
            if (boat.groupKey == deletedGroupKey) // The boats from the deleted group now have the key from group 0
            {
                boat.groupKey = 0;
            }
        }

        BoatController.Instance.SetGroupGoal(newTarget); // the boats of the previous group have to swim towards the target of group 0 now.
        
    }

    public int GetGroupKey(int optionIndex)
    {
        string groupID = options.DropDownGroupOptions[optionIndex].text; // This String looks something like this: Group (number)
        string ID = string.Empty; // Where the ID number will be stored at after extracting it from the string inside the group 
        int IDnumber = 0;

        for (int s = 0; s < groupID.Length; s++)
        {
            if (char.IsDigit(groupID[s]))
            {
                ID += groupID[s];
            }
        }
        IDnumber = int.Parse(ID);

        return IDnumber;
    }

    public void SetGroupKey()
    {
        BoatUIRep = transform.parent;

        int IDnumber = uiRep.GetBoatID(BoatUIRep);

        Boat boat = BoatController.Instance.boatList[IDnumber];

        boat.groupKey = dropdownGroupMenu.value;

    }

    public void SetGroupColor() //is called when a group gets chosen inside of a dropdown menu, by OnValueChanged() (Unity build in)
    {
        transform.GetChild(0).GetComponent<TMP_Text>().color = groupColors[GetComponent<TMP_Dropdown>().value];
    }

    // Individual Colors for 25 groups (group 0 excluded, group 0 is just white, the last group too because it is just black):

    static Color group1Color = new Color(243, 182, 255, 255);
    static Color group2Color = new Color(194, 182, 255, 255);
    static Color group3Color = new Color(182, 246, 254, 255);
    static Color group4Color = new Color(182, 255, 204, 255);
    static Color group5Color = new Color(255, 251, 183, 255);
    static Color group6Color = new Color(255, 182, 193, 255);
    static Color group7Color = new Color(231, 109, 255, 255);
    static Color group8Color = new Color(255, 109, 109, 255);
    static Color group9Color = new Color(133, 109, 255, 255);
    static Color group10Color = new Color(109, 216, 254, 255);
    static Color group11Color = new Color(109, 255, 153, 255);
    static Color group12Color = new Color(255, 150, 131, 255);
    static Color group13Color = new Color(255, 230, 123, 255);
    static Color group14Color = new Color(214, 0, 255, 255);
    static Color group15Color = new Color(62, 29, 226, 255);
    static Color group16Color = new Color(170, 170, 85, 255);
    static Color group17Color = new Color(0, 182, 87, 255);
    static Color group18Color = new Color(218, 207, 5, 255);
    static Color group19Color = new Color(255, 158, 34, 255);
    static Color group20Color = new Color(215, 63, 88, 255);
    static Color group21Color = new Color(91, 0, 109, 255);
    static Color group22Color = new Color(0, 60, 109, 255);
    static Color group23Color = new Color(69, 109, 0, 255);
    static Color group24Color = new Color(109, 67, 14, 255);

    Color[] groupColors = { Color.white, group1Color/255 , group2Color/255, group3Color / 255, group4Color / 255 , group5Color / 255,
                                            group6Color / 255, group7Color / 255, group8Color / 255, group9Color / 255, group10Color / 255,
                                            group11Color / 255, group12Color / 255, group13Color / 255, group14Color / 255, group15Color / 255,
                                            group16Color / 255, group17Color / 255, group18Color / 255, group19Color / 255, group20Color / 255,
                                            group21Color / 255, group22Color / 255, group23Color / 255, group24Color / 255, Color.black};

}
