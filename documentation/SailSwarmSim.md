# SailSwarmSim 

# User Documentation

## Start, quit and reload the simulation 

### Start

After opening the executable (windows) or the app (macOS), the user will see a big button in the middle of the screen with "start" written on it.
By clicking on the button, a single boat will be created and the user can interact with the UI and the terrain.
The picture below, is what the user will see after clicking on start. 
 ![wholeBeginningScene.png](./Assets/wholeBeginningScene.png) 
### Quit 

![quitButton.png](./Assets/quitButton.png)

The quit button is located in the upper right corner. Clicking on the button immediately exits the simulation. 
### Reload

![reloadButton.png](./Assets/reloadButton.png)

Below the Quit button is the reload button. By clicking on reload, every boat and group gets deleted, so the scene looks just like it did at the start.

## Manage the sailboats

Every boat that is currently on the map is being represented with a row inside the UI window:

![boatUIRepresentation.png](./Assets/boatUIRepresentation.png)

Every boat has an individual number, in the example above it is the number 0.
To delete a boat, the user has to click on the red button with the X on it.
Every boat belongs to a group and by clicking on the dropdown menu on the right the user can choose which group the boat should belong to.

![BURwithOpenDropDown.png](./Assets/BURwithOpenDropDown.png)

### Add new boats

The button to add a boat is in the upper left corner with "Add Boat" written on it. 

![addBoat.png](./Assets/BURwithOpenDropDown.png)
After clicking on it the user will see another boat appearing on the terrain as well as a new row inside the UI window.
A newly created boat will be put inside group 0 by default. 

### Selecting boats

![selectedAndNotselectedBoats.png](./Assets/selectedAndNotselectedBoats.png)

By clicking on a row, a boat is being selected, which highlights the selected row with darker background. The user can select multiple boats, as well as having no boat being selected. 
To deselect a boat, one has to click on the selected boat, inside the UI window, again. 
The selected boat itself will be highlighted with a thicker outline: 

![outlinedselectedboat.png](./Assets/outlinedselectedboat.png)

In order to make the boat(s) swim towards a goal or a buoy, at least one boat has to be selected. Every boat that is selected in this moment, will react to any user input on the terrain, while the other not selected boats will either stand still or follow through with the last order they 
were given.
## Manage groups

### Add groups

![addGroup.png](./Assets/addGroup.png)

The button which is to the right of the "Add Boat" button is the "Add Group" button, which, like the name implies, adds a group. After clicking on the "Add Group" button every dropdown menu will be updated with an additional group:

![dropDownMenuOfBoat.png](./Assets/dropDownMenuOfBoat.png)

After clicking on the button 3 times, the dropdown menu will display groups 0 - 3. 
Group 0 exists at the start already, as it is the default group

### Delete groups

To delete a group, the user has to open the dropdown menu in the top right corner and select the group they want to delete.

![DeleteGroupDropDownMenu.png](./Assets/DeleteGroupDropDownMenu.png)

After choosing a group, the dropdown menu will close. If the user opens the dropdown menu again, it will display an updated version where the deleted group is missing. 
This is the case for every dropdown menu that is currently in the scene. 
Group 0 is an exception: It is the default group and can't be deleted. Every boat that was inside the group that has been deleted, will be assigned to group 0.
### 25 Groups with individual colors

![groupsHaveDifferentColors.png](./Assets/groupsHaveDifferentColors.png)

It is possible to create up to 25 groups, which are all color coded with 25 individual colors. 

### Choosing a "group Leader"

![selectingAgroupLeader.png](./Assets/selectingAgroupLeader.png)

It is enough to select one boat to make the whole group, which the selected boat is inside of, react to user input. Essentially the user can choose a "leader" for the group, where every other boat will do what the leader does. It is also possible to select every member of a group, which results in the same outcome, but it is not practical. 
In the example picture above, boat 2 is selected and boat 2 is inside group 1, therefore, if the user chooses a goal on the terrain the boats have to drive to, boat 1, 2 and 3 would swim towards the given goal, while the rest of the boats would not react to the new input. 

## Give groups a goal to swim to

While at least one boat is selected, the user has to simply click on the terrain to generate a path the group will be following. 
If the user tries to click on land nothing will happen, a goal can only be set by clicking on water.

![pathFinding.png](./Assets/pathFinding.png)

In the example above, the user has given Group 0 a path, by clicking on the terrain. The red arrow above the boats is a marker that shows where the
user has recently clicked, with other words it displays where the goal is. 
Every boat draws a line behind them, this marks the path they have took. The lines color correlates with the color of the group.

![differentGroupsDifferentPaths.png](./Assets/differentGroupsDifferentPaths.png)

In this example, group 1 has been given a different goal than group 4.

## Make boats circle around buoy

Just like how the user has to click on the terrain to give the boats a goal, one has to click on a buoy the boats are supposed to circle around.
The sailboats will swim towards the buoy and when they are close enough, they will start to circle around the chosen buoy. 

![boatsCircleBuoy.png](./Assets/boatsCircleBuoy.png)

## Camera controls

There are three stages/modes the camera can be in: Focus boat mode, Free mode, Locked mode

### Focus boat mode

This is the mode that the simulation starts with. In this mode, the camera focuses on a boat, meaning it is following a boat everywhere it goes.
With the **keys A** and **D**, the user can change on what boat the camera should be focusing right now. 
The boats are all stored inside of a list and key **A** switches to the boat that comes **before** the boat that is being focused right now and **D** goes to the one that comes **next**. 

### Free mode

In order to enter "Free mode", the user has to press the **key F**. Inside this mode, the camera can be controlled with the **keys A,S,D,W**, this will move
the camera to the left, right, front and back. The direction the camera will move towards is determined by the position of the mouse. 
With the mouse the user can look around as well. 
To exit "Free mode", press **F** again.

### Locked mode

During Free mode, the user can enter Locked mode by pressing **the key L**.. In this mode the user can control the mouse without moving the 
camera. To exit Locked and enter Free mode one has to press **L** again. While in Locked mode, pressing **F** enters Focus boat mode. 

# Developer Documentation

## Compiling and building

The code for this project was written in unity and can therefore only be compiled inside unity in its current state. 
Unity has to be used for building this project as well. 
## Dependencies 

The code was written in Unity 2022.3.15f1. It is possible that some things may not work in other versions. 

## Code Structure

### User input

The ``UserInput`` class primarily registers the mouse clicks of the user, either on the terrain or on buoys, and stores the position of the click.
This stored information is than being given to the boats via the ``BoatController`` instance, where the clicks position is being used as the new goal
for the boats to navigate to. All of this is done inside of the Unity build in method ``Start()``.

Furthermore, ``UserInput`` differentiates between a mouse click inside the scene and on a UI element, because a mouse click on UI should not
trigger any changes on the terrain, which is behind the UI window. Therefore, a click on the UI only effects the UI and nothing else. 

### Flowfields 

A flowfield is made out of a grid and each cell of this grid contains a vector. Those vectors form a path to a goal cell, which in this case is the cell
the user clicked on, by pointing to the next neighbor cell that is one step closer to the goal cell. 
By treating the grid like a graph, where the cells are the vertices and all vertices are connected with their direct neighbors, including diagonally,
Dijkstra can be used to calculate multiple potential paths that lead to the goal cell. 

The Instance/class ``FlowFieldController``  has the task to create and delete flowfields, which are defined by the ``FlowField`` class,  
while also keeping track on how many flowfields currently exist. For that, the method ``MakeFlowFieldForPosition()`` is responsible for the creation and 
``RemoveFlowField()`` for deletion. It also defines what the size of the cells and the grid will be.

The ``FlowField`` class stores its cell size, grid size and a list of boats which currently are following the flowfield. It is also responsible for calculating
paths, where it utilizes Dijkstra like previously mentioned, which got implemented inside the method ``GenerateVectors()``, while ``cellNeighbors()`` and 
the class ``CellDistanceComparer`` provide necessary information for Dijkstra to work.

Every cell is defined by the ``Cell`` class, which stores its own coordinates, one for the world position and one in context of the grid. 
If a buoy is inside it is determined with the bool variable ``isBuoyCell`` and if it is a reachable cell or not, meaning if the cell is on water or land, is determined with ``isReachable``. 
If a cell is not reachable or on land, it will be excluded from the graph that Dijkstra will calculate with. 
When the goal is a cell with a **buoy**, the flowfield also creates paths leading to this cell but with the difference that the first two cell rows around the buoy
get vectors that point around the buoy forming a circle or a loop. This will cause the boats to circle around the buoy. ``IsBuoyCell()`` checks if the current cell has a buoy inside of it, 
``SetLoopFlowVectorsForBojen()`` forms the circle around the cell with a buoy and uses the information given by ``GetNeighborOffsets()`` to overwrite either the first row around the cell
or the second one. ``SetLoopFlowVectorsForBojen()`` is called inside ``GenerateVectors()``, if the goal cell has a buoy. 

### Boats

A single sailboat is defined by the class ``Boat`` and every boat in the scene is being handled by the instance/class ``BoatController``. 
Every boat stores in which group it belongs to, what the recent goal, with the method ``SetGoal()``, it has to navigate to is and what its flowfield is. The steering behavior of the sailboats is being calculated and handled inside ``Boat`` too. The steering behavior is being calculated by ``separationBehaviour()``, ``cohesionBehaviour()`` and ``alignmentBehaviour()``, while 
``FlowFieldFollowing()`` makes sure the boats stay on their path. All those 4 vectors, which the 4 before mentioned methods return, are being added together inside of the Unity build 
in method ``Update()`` to get the right velocity and positioning for the boats. 

The ``BoatController`` handles creation, deletion and the determination of a groups goal with the method ``SetGroupGoal()``, where only the boats receive the new goal, that have a group
key which is part of the list ``selectedGroupKeys``. This makes sure, that only the groups selected by the user, react and swim to the newly set goal. 
``BoatController`` also keeps a list of all the currently existing boats and keeps track to what group all of them belong to. It also communicates to the camera what boat it should be focusing on. This will be discussed further inside the camera section.
### Boat and Flowfield relationship

Every boat knows to which flowfield it belongs to and every flowfield is aware of how many and what boats are currently following it with the list ``boats<>``. 
Right after a boat has been created it does not belong to a flowfield yet. Only after the user gives the group of the newly created boat, a new goal, is where the boat is now part 
of a flowfields boat list. By choosing a new goal, a new flowfield is being created and all the boats inside of the selected group, will be put inside of the boat list of the newly created flowfield. 
Every time a boat gets deleted, it notifies its flowfield with ``NotifyOnDelete()``, so it can check if it has any boats left. If the boat list of a flowfield is empty, the flowfield will be removed 
by the ``FlowFieldController``. 
By deleting a group, the flowfield of this group of boats, gets removed as well. That's because a group of boats primarily interact as a swarm, due to 
the flowfield they share. After the deletion of a group, the boats previously inside of the deleted group are now part of group 0 and will take on the next flowfield that is being created for the
boats of group 0. 

### Groups

The class ``GroupController`` is similar to the previous controllers, with the difference that it is not a singleton, but it also handles deletion and creation of the groups as well as the constant 
updating of the dropdown menus after every deletion or creation. The groups are being stored inside a dictionary called ``Groups<>`` where the groupkey and the respecitve flowfield for each 
are saved.  For the option list that is displayed inside the dropdown menus, the class ``GroupOptionsList`` has a list ``DropDownGroupOptions`` which stores all the current options for all dropdown menus. Multiple dropdown menus can exist at the same time, but they all should share the same list of options, which is why the list of options is stored inside its own class. 
There is a difference between the group key and the index of an option based on the dropdown menu, which is why the method ``GetGroupKey()`` is there to get the group key out of 
string that is inside of the drop down menu. This is especially important for deletion, because not only should the option be deleted but the group  should be removed from ``Groups<>`` as well. 
``SetGroupKey()`` gives a boat the groupkey, based on the group that was chosen inside of the dropdown menu. 
``GroupController`` also stores 25 individual colors for each group. ``SetGroupColor()`` sets the fonts color of an option based on the index the option has inside of the dropdown menu, this
also represents the color with which the group that is listed inside the option will be associated with. 

### GUI

There are two classes for the UI: the ``GUI`` class and the ``UIRep`` class. 
The ``GUI`` class is placed on the game object ``Canvas``, this game object is the parent of all objects that are part of the user interface. The following methods are part of the ``GUI`` class:
``CreateBoat()`` executes after the user has pressed the "Add Boat" button and ``CreateGroup()`` executes after the "Add Group" button got pressed. ``CreateBoat()`` calls the method inside 
``BoatController`` with the same name, to create a new boat but also to create a duplication of ``BoatUIRep_Template``, which will be a new row inside the UI window that represents the 
newly created boat. 
``CreateGroup()`` calls the method with the same name inside ``GroupController`` and ``GroupController`` is a component of the game object ``Dropdown`` which is a child of ``BoatUIRep_Template``. Therefore, it handles the dropdown menu part of the UI.
``ReloadScene()`` is for the reload button and just deletes all boats and groups that are currently in the scene, to give the user a fresh start. 
``Exit()`` just quits the program.
``StartSim()`` executes after the user has clicked on the "Start" button, which is the first thing on the screen the user will see right after opening the program. The method creates the first 
boat and the default group 0 and the user can only interact with the scene or UI after the they have clicked on "start".

The ``UIRep`` class is a component of the ``BoatUIRep_Template`` game object, such the ``DeleteBoat()`` method is part of the ``UIRep``, where the method with the same name of 
``BoatController`` is called first and than it destroys itself. This means the game object, the class is a part of, gets completely deleted. To delete a boat and its corresponding ``BoatUIRep`` game object that way is easier to handle in contrast if the deletion happened inside the class ``GUI``.
``Selected()`` gets called, if the user clicked on a UI representation of a boat and adds the groupkey of the boat to the ``selectedGroupKeys`` list of ``BoatController`` and changes the 
objects status to either selected or deselected. 
``ValueChangeOnSelected()`` updated the ``selectedGroupKeys`` list, if a boat changed groups while currently being selected. 
``GetBoatID()`` gets the number from the string that is the name of a boat and is displayed in the UI. 

### Currently unused code

The code that is not being used right now conflicted with the steering behavior of the boats and because of time constrains this conflict couldn't be resolved yet.
However, because of future work, the code remains in case it is helpful for furthering the simulation. 

#### Rudder, keel and hull forces

In the class ``Boat`` are three methods: ``calculateRudderWaveForce()``, ``calculateKeelWaveForce()`` and ``calculateHullWaveForce()``, right now they return a simple vector that is
calculated by multiplying wave forces with a respective factor. 

#### Sail, rudder rotation and thrust implementation

Furthermore, the class ``Boat`` also contains methods to calculate the thrust strength with ``WindSailToThrust()`` and angle with the ``GaussianDistribution()`` method. 
The angle of the sail and rudder is being calculated with ``SailAngle()`` and ``RudderAngle()``
#### IWindProvider and IWaterProvider

``IWindProvider`` and ``IWaterProvider`` are Interfaces that provide the strength and angle of either water or wind at a given position. 