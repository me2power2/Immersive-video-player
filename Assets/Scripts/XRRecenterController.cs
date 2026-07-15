using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public class XRRecenterController : MonoBehaviour
{
    private readonly List<XRInputSubsystem> inputSubsystems = new();

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.cKey.wasPressedThisFrame)
        {
            Recenter();
        }
    }

    private void Recenter()
    {
        inputSubsystems.Clear();
        SubsystemManager.GetSubsystems(inputSubsystems);

        foreach (XRInputSubsystem subsystem in inputSubsystems)
        {
            if (subsystem.running && subsystem.TryRecenter())
                return;
        }

        Debug.LogWarning("XR recentering was not supported.");
    }
}