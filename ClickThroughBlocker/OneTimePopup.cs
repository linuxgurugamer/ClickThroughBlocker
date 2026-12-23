using System;
using System.IO;

using KSP.IO;
using UnityEngine;
using ClickThroughFix;
using System.Reflection;

namespace ClickThroughFix
{
    [KSPAddon(KSPAddon.Startup.SpaceCentre, false)]
    public class OneTimePopup : MonoBehaviour
    {
        internal static OneTimePopup Instance = null;
        const int WIDTH = 600;
        const int HEIGHT = 400;
        Rect popupRect = new Rect(300, 50, WIDTH, HEIGHT);
        bool visible = false;
        static string popUpShownCfgPath { get { 
                return Path.Combine(
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "../PluginData/PopUpShown.cfg"); ; 
            } }

        string cancelStr = "Cancel (window will open next startup)";
        Game curGame;

        // Set by ClearInputLocks while it adds the mode window (right-click on the toolbar
        // button), so the window opens without changing the save's showPopup setting.
        internal static bool forceShow = false;
        bool isModeWindow = false;
        bool closing = false;

        public void Awake()
        {
            //popUpShownCfgPath = Path.Combine(
            //    Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "../PluginData/PopUpShown.cfg");
            if (HighLogic.CurrentGame != curGame)
            {
                ClearInputLocks.focusFollowsclick = HighLogic.CurrentGame.Parameters.CustomParams<CTB>().focusFollowsclick;
                curGame = HighLogic.CurrentGame;
            }
            isModeWindow = forceShow;
            if (!isModeWindow && !HighLogic.CurrentGame.Parameters.CustomParams<CTB>().showPopup)
            {
                closing = true;
                Destroy(this);
                return;
            }
            Instance = this;
        }

        public void Start()
        {
            if (closing)
                return;

            visible = true;
            universalClickBlocking = HighLogic.CurrentGame.Parameters.CustomParams<CTB>().universalClickBlocking;
            if (isModeWindow)
            {
                visible = true;
                focusFollowsClick = oldFocusFollowsClick = HighLogic.CurrentGame.Parameters.CustomParams<CTB>().focusFollowsclick;
                focusFollowsMouse = oldFocusFollowsMouse = !focusFollowsClick;
                cancelStr = "Cancel";
            }
            else
            {
                if (visible)
                    DontDestroyOnLoad(this);
            }
            popupRect.x = (Screen.width - WIDTH) / 2;
            popupRect.y = (Screen.height - HEIGHT) / 2;

        }

        void OnDestroy()
        {
            Instance = null;
        }


        public void OnGUI()
        {
            if (visible)
            {
                GUI.skin = HighLogic.Skin;
                //popupRect = GUILayout.Window(847733455, popupRect, PopUpWindow, "Click Through Blocker Focus Setting");
                popupRect = ClickThruBlocker.GUILayoutWindow(84733455, popupRect, PopUpWindow, "Click Through Blocker Focus Setting");
            }
        }

        bool focusFollowsMouse = false;
        bool focusFollowsClick = false;
        bool oldFocusFollowsMouse = false;
        bool oldFocusFollowsClick = false;
        bool universalClickBlocking = false;
        void PopUpWindow(int id)
        {
            GUILayout.BeginVertical();
            GUILayout.Space(10);
            GUILayout.Label("Up until this release, the Click Through Blocker (CTB) has used a model of");
            GUILayout.Label("Focus-Follows-Mouse, meaning that the focus was on whatever window the mouse was");
            GUILayout.Label("over.  This release provides a new model of Focus-Follows-Click, which means that");
            GUILayout.Label("you will need to click on a window for that window to have the focus, and the focus");
            GUILayout.Label("won't leave the window without clicking outside the window");
            GUILayout.Space(10);
            GUILayout.Label("This window will only appear once to offer the choice of focus model.  It can always");
            GUILayout.Label("be changed in the stock settings window, under the Click-Through-Blocker tab");
            GUILayout.Space(20);
            focusFollowsMouse = GUILayout.Toggle(focusFollowsMouse, "Focus-Follows-Mouse");
            focusFollowsClick = GUILayout.Toggle(focusFollowsClick, "Focus-Follows-Click");
            if (focusFollowsMouse && !oldFocusFollowsMouse)
            {
                oldFocusFollowsMouse = true;
                focusFollowsClick = oldFocusFollowsClick = false;
            }
            if (focusFollowsClick && !oldFocusFollowsClick)
            {
                oldFocusFollowsClick = true;
                focusFollowsMouse = oldFocusFollowsMouse = false;
            }
            GUILayout.Space(10);
            universalClickBlocking = GUILayout.Toggle(universalClickBlocking,
                "Universal IMGUI click-through blocking (covers mods that don't use CTB)");
            if (!focusFollowsClick && !focusFollowsMouse)
                GUI.enabled = false;
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Save as global default for all new saves"))
            {
                SaveGlobalDefault(focusFollowsClick, universalClickBlocking);
            }
            if (GUILayout.Button("Accept"))
            {
                HighLogic.CurrentGame.Parameters.CustomParams<CTB>().focusFollowsclick = focusFollowsClick;
                HighLogic.CurrentGame.Parameters.CustomParams<CTB>().universalClickBlocking = universalClickBlocking;
                ClearInputLocks.universalClickBlocking = universalClickBlocking;
                HighLogic.CurrentGame.Parameters.CustomParams<CTB>().showPopup = false;
                CreatePopUpFlagFile();
                ClearInputLocks.ClearInputLocksToggle();
                visible = false;
                Destroy(this);
            }
            GUI.enabled = true;

            if (GUILayout.Button(cancelStr))
            {
                visible = false;
                ClearInputLocks.ClearInputLocksToggle();
                Destroy(this);
            }
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
            GUI.enabled = true;
            GUI.DragWindow();
        }

        static string GlobalDefaultFile
        {
            get
            {
                return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "/../Global.cfg";
            }
        }

        static internal void SaveGlobalDefault(bool focusFollowsClick, bool universalClickBlocking)
        {
            if (System.IO.File.Exists(GlobalDefaultFile))
            {
                ConfigNode currentNode = ConfigNode.Load(GlobalDefaultFile);
                bool ffb = false, ucb = false;
                if (currentNode != null &&
                    currentNode.TryGetValue("focusFollowsClick", ref ffb) &&
                    currentNode.TryGetValue("universalClickBlocking", ref ucb))
                {
                    if (ffb == focusFollowsClick && ucb == universalClickBlocking)
                        return;
                }
            }

            ConfigNode node = new ConfigNode();
            node.AddValue("focusFollowsClick", focusFollowsClick);
            node.AddValue("universalClickBlocking", universalClickBlocking);
            node.Save(GlobalDefaultFile);
        }

        // Returns Global.cfg when the global default applies to game g, else null.
        // A save with "Focus change is global" turned off keeps its own settings.
        // The game is passed in, because HighLogic.CurrentGame is not (yet) the game being
        // created or loaded when onGameStateCreated fires.
        static ConfigNode LoadGlobalDefault(Game g)
        {
            if (g != null && !g.Parameters.CustomParams<CTB>().global)
                return null;
            if (!System.IO.File.Exists(GlobalDefaultFile))
                return null;
            ConfigNode node = ConfigNode.Load(GlobalDefaultFile);
            if (node == null)
                Debug.LogError("ClickThroughBlocker: Global.cfg could not be read: " + GlobalDefaultFile);
            return node;
        }

        static internal bool GetGlobalDefault(Game g, ref bool b)
        {
            ConfigNode node = LoadGlobalDefault(g);
            return node != null && node.TryGetValue("focusFollowsClick", ref b);
        }

        static internal bool GetGlobalDefaultUniversal(Game g, ref bool b)
        {
            ConfigNode node = LoadGlobalDefault(g);
            return node != null && node.TryGetValue("universalClickBlocking", ref b);
        }

        static internal void CreatePopUpFlagFile()
        {
            RemovePopUpFlagFile(); // remove first to avoid any overwriting
            try
            {
                System.IO.File.WriteAllText(popUpShownCfgPath, "popupshown = true");
            }
            catch (Exception e)
            {
                Debug.LogError("ClickThroughBlocker: Could not write " + popUpShownCfgPath + ": " + e.Message);
            }
        }

        static public void RemovePopUpFlagFile()
        {
            try
            {
                if (System.IO.File.Exists(popUpShownCfgPath))
                    System.IO.File.Delete(popUpShownCfgPath);
            }
            catch (Exception e)
            {
                Debug.LogError("ClickThroughBlocker: Could not delete " + popUpShownCfgPath + ": " + e.Message);
            }
        }
    }
}
