using UnityEngine;
using UnityEngine.UI;

public class LoopToggleController : MonoBehaviour
{
    [SerializeField] private Toggle loopToggle;

    private void Start()
    {
        bool savedLoop = PlayerPrefs.GetInt("Loop", 0) == 1;

        loopToggle.isOn = savedLoop;
        VideoSession.Loop = savedLoop;

        loopToggle.onValueChanged.AddListener(UpdateLoop);
    }

    private void UpdateLoop(bool isOn)
    {
        VideoSession.Loop = isOn;

        PlayerPrefs.SetInt("Loop", isOn ? 1 : 0);
        PlayerPrefs.Save();
    }
}