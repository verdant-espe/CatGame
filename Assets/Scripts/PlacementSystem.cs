using System;
using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEditor.Rendering;

public class PlacementSystem : MonoBehaviour
{
    // Used to detect which position on the ground you're selecting using the mouse pointer
    [SerializeField] GameObject cellIndicator;

    // Creates a private property for InputManager
    [SerializeField] private InputManager inputManager;

    // References the grid
    [SerializeField] private Grid grid;

    // References database
    [SerializeField] private InteractablesDatabase database;

    // References item selected from index
    private int selectedInteractableIndex = -1;

    // Triggers on and off grid visualization
    [SerializeField] private GameObject gridVisual;

    // Creates data for terrain ground and blocks
    private GridData groundData, blockData;

    // Creates a preview of the item
    private Renderer previewRenderer;

    // Creates placement preview
    private Vector3Int lastDetectedPosition = Vector3Int.zero;

    // References InteractablePlacer
    [SerializeField] private InteractablePlacer interactablePlacer;

    // References BadCatCarryDrop
    [SerializeField] private BadCatCarryDrop carryDrop;

    private void Start()
    {
        StopPlacement();

        // Defines groundData
        groundData = new GridData();

        // Defines blockData
        blockData = new();

        // Accesses preview of item
        previewRenderer = cellIndicator.GetComponentInChildren<Renderer>();
    }

    public void StartPlacement(int ID)
    {
        // Calls StopPlacement
        StopPlacement();

        // Diasables carry script
        carryDrop.enabled = false;

        // Called when interactable has ID, can be placed
        gridVisual.SetActive(true);

        // Returns index of an interactable
        selectedInteractableIndex = database.interactableData.FindIndex(data => data.ID == ID);
        
        // If interactable doesn't have ID, print message to debug console
        if(selectedInteractableIndex < 0)
        {
            Debug.LogError($"No ID found {ID}");
            return;
        }

        // Shows where interactable will be placed
        cellIndicator.SetActive(true);

        // Places down item
        inputManager.OnClicked += PlaceStructure;

        // Stops placement after left mouse button is clicked
        inputManager.OnExit += StopPlacement;
    }

    public void StartRemoving()
    {
        // Calls StopPlacement
        StopPlacement();

        // Enables gridVisual
        gridVisual.SetActive(true);

        // Enables indicator
        cellIndicator.SetActive(false);

        // Gets the selected position of the mouse
        Vector3 mousePosition = inputManager.selectGroundPos();

        // Converts mouse position to the grid
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);

        // Sets selectedInteractableIndex
        selectedInteractableIndex = 0;

        // Removes item
        interactablePlacer.RemoveItem(ItemSelector.lastSelectedItem);

        // When mouse is clicked, item is removed
        inputManager.OnClicked -= PlaceStructure;

        // Stops remove after click
        inputManager.OnExit += StopPlacement;
    }

    private void PlaceStructure()
    {
        // If pointer is over UI, return
        if (inputManager.IsPointerOverUI())
        {
            return;
        }
        // Gets the selected position of ground
        Vector3 mousePosition = inputManager.selectGroundPos();

        // Converts mouse position to the grid
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);

        // Checks validity of placement
        bool placementValidity = CheckPlacementValidity(gridPosition, selectedInteractableIndex);

        // If placementValidity is false, return
        if (placementValidity == false)
            return;

        // sets index equal to PlaceItem
        int index = interactablePlacer.PlaceItem(database.interactableData[selectedInteractableIndex].Prefab, grid.CellToWorld(gridPosition));

        // If selectedData and interactableData equals 0, return ground and block data
        GridData selectedData = database.interactableData[selectedInteractableIndex].ID == 0 ? groundData : blockData;

        // Accesses item from list
        selectedData.AddItemAt(gridPosition, database.interactableData[selectedInteractableIndex].Size, database.interactableData[selectedInteractableIndex].ID, index);

    }

    private bool CheckPlacementValidity(Vector3Int gridPosition, int selectedInteractableIndex)
    {
        GridData selectedData = database.interactableData[selectedInteractableIndex].ID == 0 ? groundData : blockData;

        // Returns size of interactableData
        return selectedData.CanPlaceItemAt(gridPosition, database.interactableData[selectedInteractableIndex].Size);
    }

    // Stops player from placing down items when Esc key is pressed
    private void StopPlacement()
    {
        // References BadCatCarryDrop script from player
        carryDrop = GameObject.Find("BadCat").GetComponent<BadCatCarryDrop>();

        // Enables carry script
        carryDrop.enabled = true;

        // Resets when index equals -1
        selectedInteractableIndex = -1;

        // Hides grid visual
        gridVisual.SetActive(false);

        // Hides indicator
        cellIndicator.SetActive(false);

        // Unassigns PlaceStructure to OnClicked
        inputManager.OnClicked -= PlaceStructure;

        // Unassigns StopPlacement to OnExit
        inputManager.OnExit -= StopPlacement;
    }

    private void Update()
    {
        // If selectedInteractableIndex is greater than 0, return
        if (selectedInteractableIndex < 0)
            return;

        // Gets the selected position of ground
        Vector3 mousePosition = inputManager.selectGroundPos();

        // Converts mouse position to the grid
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);

        // If lastDetectedPosition is not equal to gridPosition, change cell indicator colors (Placing an item)
        if (lastDetectedPosition != gridPosition)
        {
            // Checks validity of placement
            bool placementValidity = CheckPlacementValidity(gridPosition, selectedInteractableIndex);

            // If placementValidity is false, make indicator red
            previewRenderer.material.color = placementValidity ? Color.lightGreen : Color.red;

            // Converts grid position back to world position
            cellIndicator.transform.position = grid.CellToWorld(gridPosition);
        }

        // If lastDetectedPosition is not equal to gridPosition and item is active in hierarchy, change cell indicator colors (Removing an item)
        if (lastDetectedPosition != gridPosition && ItemSelector.lastSelectedItem.gameObject.activeInHierarchy)
        {
            // Checks validity of placement
            bool placementValidity = CheckPlacementValidity(gridPosition, selectedInteractableIndex);

            // If placementValidity is false, make indicator red
            previewRenderer.material.color = placementValidity ? Color.lightBlue : Color.darkRed;

            // Converts grid position back to world position
            cellIndicator.transform.position = grid.CellToWorld(gridPosition);
        }
    }
}
