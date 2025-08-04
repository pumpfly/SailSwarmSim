using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class BoatController : MonoBehaviour
{
    private static BoatController _Instance;
    public static BoatController Instance
    {
        get
        {
            if (!_Instance)
            {
                //Creating a Singelton:
                _Instance = new GameObject().AddComponent<BoatController>();
                _Instance.name = _Instance.GetType().ToString();
                DontDestroyOnLoad(_Instance.gameObject);

                _Instance.userInput = GameObject.FindFirstObjectByType<UserInput>();
                _Instance.wind = GameObject.FindFirstObjectByType<SimpleWind>();
                _Instance.water = GameObject.FindFirstObjectByType<SimpleWater>();
                _Instance.referenceTree = GameObject.FindFirstObjectByType<ReferenceTree>(); 

                // All of the asigned variables are being explained below

                if (_Instance.userInput == null || _Instance.wind == null || _Instance.water == null)
                {
                    Debug.LogError("Unable to fetch required gameObjects when creating BoatController instance!");
                    return null;
                }
                _Instance.boatPrefab = Resources.Load("BoatWhiteBox");
                if (_Instance.boatPrefab == null)
                {
                    Debug.LogError("Unable to retrieve boat prefab!");
                    return null;
                }
            }
            return _Instance;
        }
    }

    // Listeners For notifying the camera, to focus a new boat:
    public delegate void NewBoatCallbackDelegate(Boat boat);
    public NewBoatCallbackDelegate newBoatCallback;

    public Object boatPrefab;
    public SortedDictionary<int, Boat> boatList = new SortedDictionary<int, Boat>(); // A dictionary instead of a list, because the keys have to be unique. Makes deleting boats easier.

    // For passing to the created boats
    public UserInput userInput;

    // Enviornment Forces: Currently not being used
    public SimpleWind wind;
    public SimpleWater water;

    // focusedBoatIdx is the Index of a boat which the camera is focusing on at the moment 
    private int focusedBoatIdx = 0;

    // boatID is the individual key of a boat
    public int boatID = 0;
    // the group keys of all the selected boats are inside the selectedGroupKeys list
    public List<int> selectedGroupKeys = new List<int>();

    // A reference to the ReferenceTree serves as a way to have access to GameObjects that are not directly related to the boats but need the information 
    // inside BoatController.
    public ReferenceTree referenceTree;


    [Header("Boat Configuration")]
    [SerializeField] private Vector3 maxForce = new Vector3(40, 0, 40);
    [SerializeField] private float maxSpeed = 40f;
    [SerializeField] private float minSeparation = 10f;
    [SerializeField] private float radius = 2f;
    [SerializeField] private float maxCohesion = 10f;

    // Update is called once per frame

    public void CreateBoat()
    {
        if(boatList.Count <= 100)
        {
            //the boatID is being used here to make sure that the boat that will be created after, will have a different placement on the map.  
            Object newBoat = Instantiate(boatPrefab, new Vector3(9745 + this.boatID * 23, 1.39f, 5822), Quaternion.identity);
            Boat tempBoat = newBoat.GetComponent<Boat>();

            tempBoat.wind = wind;
            tempBoat.water = water;

            tempBoat.maxForce = maxForce;
            tempBoat.maxSpeed = maxSpeed;
            tempBoat.minSeparation = minSeparation;
            tempBoat.neighborRadius = radius;
            tempBoat.maxCohesion = maxCohesion;

            tempBoat.groupKey = 0; //A freshly created boat is inside group 0 by default.
            boatList.Add(boatID, tempBoat);

            if (newBoatCallback != null)
            {
                newBoatCallback(tempBoat);
                FocusNewBoat(); //The Camera is supposed to focus on a newly created boat directly after its creation

            }

            // Creating the UI Representation of the boats:
            GameObject boatUIRep = Instantiate(referenceTree.boatUIRep_Template, referenceTree.boatListUI.transform);
            GameObject boatIDgameobject = boatUIRep.transform.Find("BoatID").gameObject;

            int boatIndx = boatList.FirstOrDefault(x => x.Value == tempBoat).Key; // The "ID" of the boat, which will be displayed in the UI

            boatIDgameobject.GetComponent<TMP_Text>().text = "Boat " + boatIndx;
            boatID++;

            //tempBoat.NotifyOnCreation();
        }
             
    }

    public void DeleteBoat(int index)
    {
        Boat b = boatList[index];
        b.NotifyOnDelete(); //Notifying the respective Flow Field that one of its boats has been deleted
        GameObject BoatsGameObject = b.gameObject;
        boatList.Remove(index);
        Destroy(BoatsGameObject);
    }

    public void SetGroupGoal(Vector3 goalpoint)
    {
        foreach (KeyValuePair<int, Boat> b in boatList)
        {
            for (int i = 0; i < selectedGroupKeys.Count; i++)
            {
                //if the group key of this boat is not inside selectedGroupKeys, its group(a boat with the same group key) is not selected and
                //therefore it should not receive the new goal
                if (b.Value.groupKey != selectedGroupKeys[i]) continue;
                b.Value.SetGoal(goalpoint);
                b.Value.GetComponentInChildren<PathLineCreator>().SetLineColor(selectedGroupKeys[i]);
            }
        }
    }

    private void FocusNewBoat() // This method is being called when a new boat has been created, so that the camera will focus the new boat
    {
        if (boatList.Count < 1)
        {
            throw new System.IndexOutOfRangeException();
        }
        focusedBoatIdx = boatList.Count - 1;
    }

    public Boat FocusNextBoat() // After the user presses D on the keyboard this method will be called and the next boat in the boatlist will be focused by the camera
    {
        if (boatList.Count < 1)
        {
            throw new System.IndexOutOfRangeException();
        }
        focusedBoatIdx = (focusedBoatIdx + 1) % boatList.Count;
        return boatList[focusedBoatIdx];
    }

    public Boat FocusPreviousBoat() // After the user presses A on the keyboard this method will be called and the previous boat in the boatlist will be focused by the camera
    {
        if (boatList.Count < 1)
        {
            throw new System.IndexOutOfRangeException();
        }
        focusedBoatIdx = (focusedBoatIdx - 1);
        if (focusedBoatIdx < 0)
        {
            focusedBoatIdx = boatList.Count - 1;
        }
        return boatList[focusedBoatIdx];
    }
}
