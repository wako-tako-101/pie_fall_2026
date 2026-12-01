using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    public bool TutorialPass = false;
    public bool FirePlate = false;
    public bool WaterPlate = false;
    public bool EarthPlate = false;
    public bool WindPlate = false;
    public bool allPlatesCompleted = false;
    [SerializeField] GameObject door;
    [SerializeField] GameObject levelCompleteVolume;
    [SerializeField] GameObject tabletColor;
    [SerializeField] GameObject tabletNoColor;
    [SerializeField] VRGuideCompanion whisp;
 

    public void CompleteSequence()
    {
        if (FirePlate && WaterPlate && EarthPlate && WindPlate)
        {
            allPlatesCompleted = true;
            door.SetActive(false);
            levelCompleteVolume.SetActive(true);
        }
    }
    public void WindPlatePressed() => WindPlate = true;
    public void EarthPlatePressed() => EarthPlate = true;
    public void WaterPlatePressed() => WaterPlate = true;
    public void FirePlatePressed() => FirePlate = true;
    public void Pass() => TutorialPass = true;
    public void EnableTabletColor()
    {
        if (FirePlate && WindPlate && WaterPlate && EarthPlate)
        {
            tabletNoColor.SetActive(false);
            tabletColor.SetActive(true);
        }
    }

}
