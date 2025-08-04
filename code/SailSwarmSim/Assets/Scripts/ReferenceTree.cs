using TMPro;
using UnityEngine;

public class ReferenceTree : MonoBehaviour
{
    // The Reference Tree serves as a way to quickly get any kind of GameObject Component from all sorts of Game Objects,
    // which hopefully results in less clutter inside other classes

    [Header("Ui related")]
    public TMP_Text boatID;
    public GameObject boatUIRep_Template;
    public GameObject boatListUI;
    public GroupController groupController;
    public GameObject bojenList;
    public GameObject targetArrow;
}
