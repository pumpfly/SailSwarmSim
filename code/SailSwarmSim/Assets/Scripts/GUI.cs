using UnityEngine;

public class GUI : MonoBehaviour
{
    public GameObject boatUIRep_Template;
    public GroupController group;
    public GroupOptionsList groupOptions; 

    private void Start()
    {
        boatUIRep_Template.SetActive(false);
    }
    public void CreateBoat()
    {
        boatUIRep_Template.SetActive(true);
        BoatController.Instance.CreateBoat();
        boatUIRep_Template.SetActive(false);
    }

    public void CreateGroup()
    {
        group.CreateGroup();
    }

    public void ReloadScene()
    {
        foreach (Transform boatUIRep in boatUIRep_Template.transform.parent)
        {
            if (boatUIRep.name == boatUIRep_Template.name) continue;
            boatUIRep.GetComponent<UIRep>().DeleteBoat();
        }
        for(int i = group.deleteDropDownMenu.options.Count-1; i > 0; i--)
        {
            group.DeleteGroup(i);
        }
        BoatController.Instance.boatList.Clear();
        BoatController.Instance.boatID = 0;

        groupOptions.DropDownGroupOptions.Clear();
        groupOptions.CreateDefaultGroup();
        group.groupKey = 0;
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void StartSim()
    {
        CreateBoat();
        group.Groups.Add(group.groupKey, null);
        transform.GetChild(3).gameObject.SetActive(false);
    }


}
