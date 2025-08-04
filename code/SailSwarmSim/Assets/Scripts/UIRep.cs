using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIRep : MonoBehaviour
{
    //UIRep is another GUI class, the difference is that it has to be placed on the boat UI representation while the actual GUI class is on the main canvas.
    Transform selectedVisualizer;
    Image selectedVisualizerImage;
    bool isSelected = true;

    private void Start()
    {
        selectedVisualizer = this.transform.Find("selectedVisualizer");
        selectedVisualizerImage = selectedVisualizer.GetComponent<Image>();
        selectedVisualizerImage.enabled = false;
    }
    public void DeleteBoat()
    {
        // The ID number of a boat is not the same as the index of the game object child it is associated with, this is why GetBoatID() is needed
        BoatController.Instance.DeleteBoat(GetBoatID(transform)); 
        Destroy(this.gameObject);
    }

    public void Selected() // gets called when the user clicks on a UI boat representation
    {
        selectedVisualizerImage.enabled = isSelected; // visualizes if the boat is selected or not
        int boatID = GetBoatID(transform);
        Boat boat = BoatController.Instance.boatList[GetBoatID(transform)];
        if (!isSelected)
        {
            BoatController.Instance.selectedGroupKeys.Remove(boat.groupKey); 
            BoatController.Instance.boatList[boatID].GetComponentInChildren<Outline>().OutlineColor = new Color(0.1886792f, 0.1886792f, 0.1886792f);
            BoatController.Instance.boatList[boatID].GetComponentInChildren<Outline>().OutlineWidth = 2.5f;

        }
        else
        {
            BoatController.Instance.selectedGroupKeys.Add(boat.groupKey);
            BoatController.Instance.boatList[boatID].GetComponentInChildren<Outline>().OutlineColor = Color.black;
            BoatController.Instance.boatList[boatID].GetComponentInChildren<Outline>().OutlineWidth = 5f;
        }

        isSelected = !isSelected; // Clicking on the UI boat representation again deselects it

    }


    // if a boat is selected and the user changes the group of the boat, while it is selected, the selectedGroupKeys list has to adapt to that change
    public void ValueChangeOnSelected() 
    {
        Transform boatListParent = transform.parent;
        if (!isSelected)
        {
            BoatController.Instance.selectedGroupKeys.Clear();
            foreach(Transform boatUIRep in boatListParent)
            {
                if (boatUIRep.name == "BoatUIRep_Template") continue;
                if (boatUIRep.transform.GetChild(0).GetComponent<Image>().enabled)
                {
                    Boat boat = BoatController.Instance.boatList[GetBoatID(boatUIRep)];
                    BoatController.Instance.selectedGroupKeys.Add(boat.groupKey);
                }
            }
            
        }
    }

    public int GetBoatID(Transform boatUIRep)
    {
        Transform child = boatUIRep.Find("BoatID");
        string boatPlusID = child.GetComponent<TMP_Text>().text; // This String looks something like this: Boat (number)
        string ID = string.Empty; // Where the ID number will be stored at after extracting it from the string inside the Boat UI Representation
        int IDnumber = 0;

        for (int s = 0; s < boatPlusID.Length; s++)
        {
            if (char.IsDigit(boatPlusID[s]))
            {
                ID += boatPlusID[s];
            }
        }

        IDnumber = int.Parse(ID);

        return IDnumber;
    }

}
