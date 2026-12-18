using ToolbarControl_NS;
using KSP.UI.Screens;
using KSP.Localization;
using System;
using System.IO;

using KSP.IO;
using UnityEngine;

namespace ClickThroughFix
{
    [KSPAddon(KSPAddon.Startup.AllGameScenes, false)]
    public class ClearInputLocks : MonoBehaviour
    {
        internal const string MODID = "CTB_ClearInputLocks_ns";
        internal const string MODID2 = "CTB_Toggle_ns";
        internal const string MODNAME = "ClickThroughBlocker: Clear Input Locks";
        internal const string MODNAME2 = "ClickThroughBlocker: Toggle Mode";
        static internal ToolbarControl toolbarControl = null;
        static internal ToolbarControl clickThroughToggleControl = null;
        static internal bool focusFollowsclick = false;
        static internal bool universalClickBlocking = false;

        const string FFC_38 = "000_ClickThroughBlocker/PluginData/FFC-38";
        const string FFM_38 = "000_ClickThroughBlocker/PluginData/FFM-38";
        const string FFC_24 = "000_ClickThroughBlocker/PluginData/FFC-24";
        const string FFM_24 = "000_ClickThroughBlocker/PluginData/FFM-24";


        void Start()
        {
            AddToolbarButton();
        }

        void AddToolbarButton()
        {
            if (toolbarControl == null)
            {
                toolbarControl = gameObject.AddComponent<ToolbarControl>();
                toolbarControl.AddToAllToolbars(null, null,
                    ApplicationLauncher.AppScenes.SPACECENTER |
                    ApplicationLauncher.AppScenes.FLIGHT |
                    ApplicationLauncher.AppScenes.MAPVIEW |
                    ApplicationLauncher.AppScenes.VAB |
                    ApplicationLauncher.AppScenes.SPH |
                    ApplicationLauncher.AppScenes.TRACKSTATION,
                    MODID,
                    "ClearInputLocks",
                    "000_ClickThroughBlocker/PluginData/lock-38",
                    "000_ClickThroughBlocker/PluginData/lock-24",
                    MODNAME
                );
                toolbarControl.AddLeftRightClickCallbacks(ClearInputLocksToggle, CallModeWindow);



                clickThroughToggleControl = gameObject.AddComponent<ToolbarControl>();
                clickThroughToggleControl.AddToAllToolbars(ToggleFocusSetting, ToggleFocusSetting,
                    ApplicationLauncher.AppScenes.SPACECENTER |
                    ApplicationLauncher.AppScenes.FLIGHT |
                    ApplicationLauncher.AppScenes.MAPVIEW |
                    ApplicationLauncher.AppScenes.VAB |
                    ApplicationLauncher.AppScenes.SPH |
                    ApplicationLauncher.AppScenes.TRACKSTATION,
                    MODID2,
                    "CTBToggle",
                    FFC_38,
                    FFM_38,
                    FFC_24,
                    FFM_24,
                    MODNAME2
                );
            }
            // The button starts in its default state; show the mode that is actually active.
            SyncFocusSetting();
            UpdateToggleIcon();
        }

        void Update()
        {
            SyncFocusSetting();
        }

        void OnDestroy()
        {
            if (toolbarControl != null)
            {
                toolbarControl.OnDestroy();
                Destroy(toolbarControl);
            }
            if (clickThroughToggleControl != null)
            {
                clickThroughToggleControl.OnDestroy();
                Destroy(clickThroughToggleControl);
            }
        }

        // The per-save setting is the single source of truth. Apply a change made in the
        // stock settings window right away instead of only on the next visit to the KSC.
        static void SyncFocusSetting()
        {
            if (HighLogic.CurrentGame == null)
                return;
            bool wanted = HighLogic.CurrentGame.Parameters.CustomParams<CTB>().focusFollowsclick;
            if (wanted != focusFollowsclick)
                SetFocusMode(wanted);
        }

        static void SetFocusMode(bool ffc)
        {
            focusFollowsclick = ffc;
            // Locks taken under the old mode would otherwise never be released.
            ClickThruBlocker.ResetAllLocks();
            UpdateToggleIcon();
        }

        static void UpdateToggleIcon()
        {
            if (clickThroughToggleControl == null)
                return;
            if (focusFollowsclick)
                clickThroughToggleControl.SetTexture(FFC_38, FFC_24);
            else
                clickThroughToggleControl.SetTexture(FFM_38, FFM_24);
        }

        static internal void ToggleFocusSetting()
        {
            bool ffc = !focusFollowsclick;
            // Store the choice in the save, so it survives a scene change and shows up
            // in the settings window.
            if (HighLogic.CurrentGame != null)
            {
                CTB settings = HighLogic.CurrentGame.Parameters.CustomParams<CTB>();
                settings.focusFollowsclick = ffc;
                if (settings.global)
                    OneTimePopup.SaveGlobalDefault(ffc, settings.universalClickBlocking);
            }
            SetFocusMode(ffc);
        }
        static internal void ClearInputLocksToggle()
        {
            InputLockManager.ClearControlLocks();
            // Keep CTB's bookkeeping in step with the cleared locks.
            ClickThruBlocker.ResetAllLocks();
            ScreenMessages.PostScreenMessage("All Input Locks Cleared", 5);
        }

        internal static MonoBehaviour modeWindow = null;
        void CallModeWindow()
        {
            //ClickThroughFix.Log.Info("CallModeWindow, modeWindow: " + (modeWindow != null));
            if (modeWindow == null)
            {
                // Open the window without touching showPopup, so Cancel doesn't make the
                // one-time popup come back at every visit to the KSC.
                OneTimePopup.forceShow = true;
                try
                {
                    modeWindow = gameObject.AddComponent<OneTimePopup>();
                }
                finally
                {
                    OneTimePopup.forceShow = false;
                }
            }
            else
            {
                Destroy(modeWindow);
                InputLockManager.ClearControlLocks();
            }
        }
    }
}
