using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Boat : MonoBehaviour
{
    //FlowField and Group management
    public Vector2 goal;
    public FlowField flowField;
    public int groupKey;

    private Vector3 forceToApply;

    //For steering behavior:
    [Header("Boat Configuration")]
    public float rotationAngle;
    public float maxSpeed;
    public Vector3 maxForce;
    public float minSeparation;
    public float neighborRadius;
    public float maxCohesion;
    public Vector3 velocity = Vector3.zero;

    Rigidbody boatRB;

    void Start()
    {
        boatRB = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Vector3 seek;
        if(flowField == null) seek = Vector3.zero;
        else seek = FlowFieldFollowing(); //The path and the goal for the boat

        Vector3 seperation = SeparationBehaviour();
        Vector3 cohesion = CohesionBehaviour();
        Vector3 alignment = AlignmentBehaviour();

        forceToApply = seek + seperation + cohesion * 0.5f + alignment;

        velocity = velocity + forceToApply * Time.deltaTime;

        float speed = velocity.magnitude;

        if (speed > maxSpeed)
        {
            velocity = velocity * maxSpeed / speed;
        }

        transform.position = transform.position + velocity * Time.deltaTime;
        if(velocity != Vector3.zero)
        {
            transform.forward = velocity.normalized; // the direction the boat is supposed to head to
        }
    }

    public void SetGoal(Vector3 goal)
    {
        //The try catch block is there so when the user clicks on a point on the map the boats can't swim to, nothing will happen.
        //The boats will keep following the old FlowField path.
        try
        {
            this.flowField = FlowFieldController.Instance.MakeFlowFieldForPosition(goal, this);
        }
        catch (InvalidOperationException e)
        {
            return;
        }
        this.goal = goal;
    }

    public void NotifyOnDelete()
    {
        if (flowField == null) return;
        flowField.RemoveBoat(this);
    }

    //////////////////// STEERING BEHAVIOR ////////////////////

    // FlowFieldFollowing calculates a force that steers the boat closer on to the path towards the goal.
    public Vector3 FlowFieldFollowing()
    {
        Vector3Int boatGridPosition = FlowFieldController.WorldToCellPoint(transform.position);

        Vector3 desiredDirection = flowField.grid[boatGridPosition.x, boatGridPosition.z].flow;

        desiredDirection = desiredDirection * maxSpeed;
        desiredDirection = desiredDirection - velocity;

        return Vector3.Scale(desiredDirection, maxForce / maxSpeed);
    }

    // Separation calculates a force to move away from all of our neighbours.
    // We do this by calculating a force from them to us and scaling it so the force is greater the nearer they are.
    // source: https://howtorts.github.io/2014/01/03/steering-flocking.html
    public Vector3 SeparationBehaviour()
    {
        Vector3 totalForce = Vector3.zero;
        int neighboursCount = 0;

        foreach(KeyValuePair<int, Boat> kvp in BoatController.Instance.boatList)
        {
            Boat boat = kvp.Value;

            if (boat == this) continue;

            //that is within the distance we want to separate from
            float distance = Vector3.Distance(transform.position, boat.transform.position);
            if (distance < minSeparation && distance > 0)
            {
                Vector3 pushForce = transform.position - boat.transform.position;
                //Scale it based on how close they are compared to our radius
                // and add it to the sum
                totalForce = totalForce + (pushForce / neighborRadius);
                neighboursCount++;

            }
        }
        if (neighboursCount == 0)
        {
            return Vector3.zero;
        }

        totalForce = totalForce / neighboursCount;
        return Vector3.Scale(totalForce, maxForce);
    }

    // Cohesion calculates the average position of our neighbours and ourself, and steers us towards it
    public Vector3 CohesionBehaviour()
    {
        Vector3 centerOfMass = transform.position;
        int neighboursCount = 0;

        foreach (KeyValuePair<int, Boat> kvp in BoatController.Instance.boatList)
        {
            Boat boat = kvp.Value;

            if (boat == this) continue;

            float distance = Vector3.Distance(transform.position, boat.transform.position);
            if (distance < maxCohesion && distance > 0)
            {
                // sum up the position of our neighbours
                centerOfMass = centerOfMass + boat.transform.position;
                neighboursCount++;
            }
        }

        if (neighboursCount == 0)
        {
            return Vector3.zero;
        }

        //Get the average position of ourself and our neighbours
        centerOfMass = centerOfMass / neighboursCount;

        Vector3 desired = centerOfMass - transform.position;
        desired = desired * maxSpeed / desired.magnitude;

        Vector3 force = desired - velocity;

        //seek that position
        return Vector3.Scale(force, maxForce / maxSpeed);
    }

    public Vector3 AlignmentBehaviour()
    {
        Vector3 averageHeading = Vector3.zero;
        int neighboursCount = 0;

        foreach (KeyValuePair<int, Boat> kvp in BoatController.Instance.boatList)
        {
            Boat boat = kvp.Value;
            float distance = Vector3.Distance(transform.position, boat.transform.position);

            if (distance < maxCohesion && boat.boatRB.velocity.magnitude > 0)
            {
                averageHeading += boat.boatRB.velocity.normalized;
                neighboursCount++;
            }
        }

        if (neighboursCount == 0)
        {
            return Vector3.zero;
        }

        averageHeading /= neighboursCount;

        Vector3 desiredSpeed = averageHeading * maxSpeed;
        Vector3 force = desiredSpeed - velocity;

        return Vector3.Scale(force, (maxForce / maxSpeed));
    }

    ////////// RUDDER, KEEL AND HULL FORCES: CURRENTLY NOT BEING USED //////////

    //Environmental forces:
    [Range(0, 1)] public float accelerationIntent = 0;
    public GameObject sail;
    public GameObject rudder;
    public IWindProvider wind;
    public IWaterProvider water;
    public float rudderWaveFactor;
    public float keelWaveFactor;
    public float hullWaveFactor;

    // caluculates force resulting from rudder-wave interaction.
    // customize for more complex calculations.
    private Vector3 calculateRudderWaveForce(float waveAngle, float waveStrength)
    {
        Vector3 waveDirection = Quaternion.Euler(0, waveAngle, 0) * new Vector3(0, 0, 1);
        waveDirection = waveDirection * waveStrength * rudderWaveFactor;

        return waveDirection;
    }

    // caluculates force resulting from keel-wave interaction.
    // customize for more complex calculations.
    private Vector3 calculateKeelWaveForce(float waveAngle, float waveStrength)
    {
        Vector3 waveDirection = Quaternion.Euler(0, waveAngle, 0) * new Vector3(0, 0, 1);
        waveDirection = waveDirection * waveStrength * keelWaveFactor;

        return waveDirection;
    }

    // caluculates force resulting from hull-wave interaction.
    // customize for more complex calculations.
    private Vector3 calculateHullWaveForce(float waveAngle, float waveStrength)
    {
        Vector3 waveDirection = Quaternion.Euler(0, waveAngle, 0) * new Vector3(0, 0, 1);
        waveDirection = waveDirection * waveStrength * hullWaveFactor;

        return waveDirection;
    }

    ///////// SAIL/RUDDER ROTATION AND THRUST IMPLEMENTATION: CURRENTLY NOT BEING USED /////////

    //Sail and rudder Behavior:
    private float sailRotation;
    [Range(0, 2)] public float velocitySteeringAdjust = 0.0714f;
    [Range(-90, 90)] public float rudderRotationAngle;
    static float GaussianDistribution(float x, float mean = 0, float stddev = 20)
    {
        /* - X is the Input value
         * - Mean of the Gaussian distribution, default is 0
         * - stddev: Standard deviation of the Gaussian distribution. Controls the spread of the curve
         * - returns: A value between 0 and 1, based on the Gaussian distribution
         */
        float exponent = -(Mathf.Pow((x - mean), 2) / (2 * (Mathf.Pow(stddev, 2))));
        return Mathf.Exp(exponent);
    }

    public (float, float) WindSailToThrust(float wind_angle)
    {
        (float, float) output; 

        wind_angle = Nfmod(wind_angle, 360); //Ensures that wind_angle is between 0 and 360
        float wind_angle_mapped = wind_angle - 180; //map [0,360] to [-180,180] for use in gaussian_distribution

        float interpolation_factor = GaussianDistribution(wind_angle_mapped); //calculating thrust angle
        float thrust_angle = wind_angle - (90 * interpolation_factor); //modifying a straight push by the amount of drag the sail can generate

        float thrust_strength = (2 - Mathf.Abs(wind_angle_mapped / 90));

        output = (thrust_angle, thrust_strength);

        return output; 
    }

    public float SailAngle(float windAngle, float accelerationIntent)
    {

        float maxSpeedRotation = windAngle - 180; 
        float minSpeedRotation = windAngle;

        float output = Mathf.Lerp(minSpeedRotation, maxSpeedRotation, accelerationIntent);


       return output;
    }

    public void RudderAngle(Vector3 goalPoint)
    {
        Vector3 boatToNextPoint = goalPoint - transform.position;
        float boatAndPathAngle = Vector3.SignedAngle(transform.forward, boatToNextPoint, Vector3.up);
        rudderRotationAngle = Mathf.Clamp(boatAndPathAngle, -90, 90);

    }

    float Nfmod(float a, float b)
    {
        return a - b * Mathf.Floor(a/b); //Modulo function because % is weird in unity 
    }

}
