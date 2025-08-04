using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// TODO: this class name is not great
public class UserInput : MonoBehaviour
{
    public Vector3 goalPoint;
    public List<Vector2Int> goalpoints = new List<Vector2Int>();

    public FlowFieldController flowFieldController;

    public InputActionMap navigationControls;

    private bool pointerIsOverUI;

    public GameObject BojenList;
    bool isBojeSelected = true;

    private void Update()
    {
        pointerIsOverUI = IsPointerOverUI();
    }

    void Start()
    {
        goalPoint = Vector3.zero;

        navigationControls["SetTarget"].performed += ctx => //If a mousclick has been peformed
        {
            RaycastHit hit;
            Ray movePosition = Camera.main.ScreenPointToRay(navigationControls["MousePosition"].ReadValue<Vector2>());


            GameObject canvas = GameObject.Find("Canvas"); // The gameobject where all the UI elements are
            GraphicRaycaster graphicRaycaster = canvas.GetComponent<GraphicRaycaster>();

            if (Physics.Raycast(movePosition, out hit) && !pointerIsOverUI)
            {
                goalPoint = hit.point;

                Vector3 convertedGoalPoint = new Vector3(goalPoint.x, 0, goalPoint.z); // We only care for the x and z axis, because the boats never have to move up or down


                if (IsRaycastHittingUIObject(convertedGoalPoint))
                {
                    return;
                }

                foreach(Transform boje in BojenList.transform) // If the raycast hits a buoy, than the outlines of this buoy should be thicker, to signal that it has been clicked on
                {
                    if(hit.collider.transform == boje)
                    {
                        boje.GetComponent<Outline>().OutlineWidth = 5f;
                        isBojeSelected = !isBojeSelected;
                    }
                    else
                    {
                        boje.GetComponent<Outline>().OutlineWidth = 2f;
                    }
                }

                BoatController.Instance.SetGroupGoal(convertedGoalPoint); // Giving boats the position of the newly set goalPoint
            }
        };

    }

    private void OnEnable() // The rest of the code is there, to prevent the raycast to go through the UI 
    {
        navigationControls.Enable();
    }

    private void OnDisable()
    {
        navigationControls.Disable();
    }

    private PointerEventData PointerData;
    private List<RaycastResult> RaycastResults = new List<RaycastResult>();
    
    private bool IsRaycastHittingUIObject(Vector2 position)
    {
        if (PointerData == null)
            PointerData = new PointerEventData(EventSystem.current);
        PointerData.position = position;
        EventSystem.current.RaycastAll(PointerData, RaycastResults);
        return RaycastResults.Count > 0;
    }

    private bool IsPointerOverUI()
    {
        // Otherwise, check if the primary pointer is currently over an UI object.
        return EventSystem.current.IsPointerOverGameObject();
    }


}
