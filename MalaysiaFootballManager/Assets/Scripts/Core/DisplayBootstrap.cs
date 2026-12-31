using UnityEngine;

namespace MalaysiaFootballManager.Core
{
    /// <summary>
    /// Locks landscape presentation and a stable HD frame pace on mobile.
    /// </summary>
    public sealed class DisplayBootstrap : MonoBehaviour
    {
        [SerializeField] int targetFrameRate = 60;

        void Awake()
        {
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Application.targetFrameRate = targetFrameRate;
            QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }
}
