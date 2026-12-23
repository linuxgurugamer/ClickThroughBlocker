using UnityEngine;


#if !DUMMY
namespace ClickThroughFix
{
    // This monitor deletes closed windows from the internal list
    // Needed for FocusFollowsWindow only

    [KSPAddon(KSPAddon.Startup.AllGameScenes, false)]
    class CBTGlobalMonitor : MonoBehaviour
    {
        void Start()
        {
            //DontDestroyOnLoad(this);
            // GameEvents.onGameSceneLoadRequested.Add(onGameSceneLoadRequested);
            FocusLock.focusLockDict.Clear();
        }

        void onGameSceneLoadRequested(GameScenes gs)
        {
            FocusLock.focusLockDict.Clear();
        }



        // Counts frames. A window that wasn't drawn for a few frames is treated as closed.
        // This used to run in FixedUpdate, which stops while the game is paused
        // (timeScale 0) and runs several times per frame at a low frame rate.
        static internal long globalTimeTics = 0;
        void Update()
        {
            globalTimeTics++;

            if (ClearInputLocks.focusFollowsclick)
            {
                foreach (var w in FocusLock.focusLockDict)
                {
                    if (w.Value.win.lastUpdated < globalTimeTics - 4)
                    {
                        FocusLock.FreeLock(w.Key, 1);
                        w.Value.win.OnDestroy();
                        break;
                    }
                }
            }
        }
    }
}
#endif