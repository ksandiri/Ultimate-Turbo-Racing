using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class RacePlacementManager : MonoBehaviour
{
    [Header("UI Reference")]
    public TextMeshProUGUI placementText;

    private List<CarRaceProgress> allCars = new List<CarRaceProgress>();
    private bool raceIsOver = false;

    void Start()
    {
        CarRaceProgress[] cars = FindObjectsByType<CarRaceProgress>(FindObjectsSortMode.None);
        allCars.AddRange(cars);
    }

    void Update()
    {
        // Stop updating live placement calculations if the player already crossed the final line
        if (!raceIsOver)
        {
            CalculatePlacements();
        }
    }

    // This public function allows OTHER scripts to get the player's current position placement string!
    public string GetPlayerPlacementString()
    {
        CalculatePlacements(); // Run one final check to be perfectly accurate

        for (int i = 0; i < allCars.Count; i++)
        {
            if (allCars[i].isPlayer)
            {
                int place = i + 1;
                string suffix = "th";
                if (place == 1) suffix = "st";
                else if (place == 2) suffix = "nd";
                else if (place == 3) suffix = "rd";

                return place + suffix;
            }
        }
        return "Unknown";
    }

    // Freeze calculations when the race terminates
    public void LockPlacements()
    {
        raceIsOver = true;
    }

    void CalculatePlacements()
    {
        if (allCars.Count == 0) return;

        allCars.Sort((carA, carB) =>
        {
            if (carA.checkpointsPassed != carB.checkpointsPassed)
            {
                return carB.checkpointsPassed.CompareTo(carA.checkpointsPassed);
            }
            else
            {
                return carA.distanceToNextCheckpoint.CompareTo(carB.distanceToNextCheckpoint);
            }
        });

        for (int i = 0; i < allCars.Count; i++)
        {
            if (allCars[i].isPlayer)
            {
                int currentPlace = i + 1;
                UpdatePlacementUI(currentPlace);
                break;
            }
        }
    }

    void UpdatePlacementUI(int place)
    {
        if (placementText != null)
        {
            string suffix = "th";
            if (place == 1) suffix = "st";
            else if (place == 2) suffix = "nd";
            else if (place == 3) suffix = "rd";

            placementText.text = "Position: " + place + suffix;
        }
    }
}