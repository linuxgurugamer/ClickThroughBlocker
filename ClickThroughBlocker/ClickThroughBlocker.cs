using System.Collections.Generic;
using UnityEngine;
using KSP.UI.Screens;


namespace ClickThroughFix
{

    public static class ClickThruBlocker
    {
#if !DUMMY2
        internal static Dictionary<int, CTBWin> winList = new Dictionary<int, CTBWin>();
#endif


        // Most of this is from JanitorsCloset, ImportExportSelect.cs

        public class CTBWin
        {
#if !DUMMY2
            //public Rect rect;
            internal int id;

            internal bool weLockedEditorInputs = false;
            internal bool weLockedFlightInputs = false;
            internal string windowName;
            internal string lockName;
            internal long lastLockCycle;
            internal double lastUpdated = 0;
            // Rect activeWindow;


            public CTBWin(int id, Rect screenRect, string winName, string lockName)
            {
#if !DUMMY
                this.id = id;
                this.windowName = winName;
                this.lockName = lockName;
                lastUpdated = CBTGlobalMonitor.globalTimeTics; // Planetarium.GetUniversalTime();
#endif
            }

            public void SetLockString(string s)
            {
                this.lockName = s;
            }
#if !DUMMY
            static Vector2 mousePos = new Vector2();
            public static bool MouseIsOverWindow(Rect rect)
            {
                // During mouse look (double right-click) KSP locks the invisible cursor to the
                // centre of the screen, so it isn't really over the window there. Locking the
                // editor camera at that moment also stops KSP from ever leaving mouse look.
                if (CameraMouseLook.MouseLocked)
                    return false;
                mousePos.x = Input.mousePosition.x;
                mousePos.y = Screen.height - Input.mousePosition.y;
                return rect.Contains(mousePos);
            }
#endif


            internal static int activeBlockerCnt = 0;
            internal static List<Part> selectedParts = null;

            // Never let the counter go below zero: CBTMonitor.Update only runs its
            // editor workaround while it is > 0.
            internal static void DecrementBlockerCnt()
            {
                if (activeBlockerCnt > 0)
                    activeBlockerCnt--;
            }

            //Lifted this more or less directly from the Kerbal Engineer source. Thanks cybutek!
            internal void PreventEditorClickthrough(Rect r)
            {
#if DUMMY
                return;
#else
                if (lockName == null || EditorLogic.fetch == null)
                    return;
                //Log.Info("ClickThruBlocker: PreventEditorClickthrough");
                bool mouseOverWindow = MouseIsOverWindow(r);
                //Log.Info("PreventEditorClickthrough, mouseOverWindow: " + mouseOverWindow);
                if (ClearInputLocks.focusFollowsclick)
                {
                    bool mouseClicked = Input.GetMouseButton(0) || Input.GetMouseButton(1);
                    if (mouseClicked)
                    {
                        if (mouseOverWindow)
                        {
                            if (!weLockedEditorInputs)
                            {
                                //Log.Info("PreventEditorClickthrough, locking on window: " + windowName);
                                //EditorLogic.fetch.Lock(true, true, true, lockName);
                                FocusLock.SetLock(lockName, win, 2);
                                weLockedEditorInputs = true;
                                activeBlockerCnt++;
                                selectedParts = EditorActionGroups.Instance != null ? EditorActionGroups.Instance.GetSelectedParts() : null;
                            }
                            //lastLockCycle = OnGUILoopCount.GetOnGUICnt();
                            return;
                        }
                        else
                        {
                            if (weLockedEditorInputs)
                            {
                                FocusLock.FreeLock(lockName, 3);
                                weLockedEditorInputs = false;
                                DecrementBlockerCnt();
                            }
                        }

                    }
                }
                else
                {
                    if (mouseOverWindow)
                    {
                        if (!weLockedEditorInputs)
                        {
                            //Log.Info("PreventEditorClickthrough, locking on window: " + windowName);
                            //EditorLogic.fetch.Lock(true, true, true, lockName);
                            FocusLock.SetLock(lockName, win, 4);
                            weLockedEditorInputs = true;
                            activeBlockerCnt++;
                            selectedParts = EditorActionGroups.Instance != null ? EditorActionGroups.Instance.GetSelectedParts() : null;
                        }
                        lastLockCycle = OnGUILoopCount.GetOnGUICnt();
                        return;
                    }

                    if (!weLockedEditorInputs) return;
                    //Log.Info("PreventEditorClickthrough, unlocking on window: " + windowName);
                    //EditorLogic.fetch.Unlock(lockName);
                    FocusLock.FreeLock(lockName, 5);

                    weLockedEditorInputs = false;
                    DecrementBlockerCnt();
                }
#endif
            }

            // Following lifted from MechJeb
            internal void PreventInFlightClickthrough(Rect r)
            {
#if !DUMMY
                //Log.Info("ClickThruBlocker: PreventInFlightClickthrough");
                bool mouseOverWindow = MouseIsOverWindow(r);
                //
                // This section for the Click to Focus option
                //
                if (ClearInputLocks.focusFollowsclick)
                {
                    bool mouseClicked = Input.GetMouseButton(0) || Input.GetMouseButton(1);
                    if (mouseClicked)
                    {
                        if (mouseOverWindow)
                        {
                            //Log.Info("PreventInFlightClickthrough, mouse clicked and over window, weLockedFlightInputs:" + weLockedFlightInputs + ", lockName: " + lockName);
                            if (!weLockedFlightInputs && !Input.GetMouseButton(1) && lockName != null)
                            {
                                //InputLockManager.SetControlLock(ControlTypes.ALLBUTCAMERAS, lockName);
                                FocusLock.SetLock(lockName, win, 6);
                                weLockedFlightInputs = true;
                            }
                        }
                        else
                        {
                            //Log.Info("PreventInFlightClickthrough, mouse clicked and NOT over window, weLockedFlightInputs:" + weLockedFlightInputs + ", lockName: " + lockName);

                            if (weLockedFlightInputs && lockName != null)
                            {
                                // InputLockManager.RemoveControlLock(lockName);
                                FocusLock.FreeLock(lockName, 7);
                                weLockedFlightInputs = false;
                            }
                        }
                    }
                }
                else
                {
                    //
                    // This section for the Focus Follows Mouse option
                    //
                    if (mouseOverWindow)
                    {
                        if (!weLockedFlightInputs && !Input.GetMouseButton(1) && lockName != null)
                        {
                            //Log.Info("PreventInFlightClickthrough, locking on window: " + windowName); ;

                            //InputLockManager.SetControlLock(ControlTypes.ALLBUTCAMERAS, lockName);
                            FocusLock.SetLock(lockName, win, 8);
                            weLockedFlightInputs = true;

                        }
                        if (weLockedFlightInputs)
                            lastLockCycle = OnGUILoopCount.GetOnGUICnt();
                    }
                    if (weLockedFlightInputs && !mouseOverWindow && lockName != null)
                    {
                        //Log.Info("PreventInFlightClickthrough, unlocking on window: " + windowName);
                        //InputLockManager.RemoveControlLock(lockName);
                        FocusLock.FreeLock(lockName, 9);
                        weLockedFlightInputs = false;
                    }
                }
#endif
            }

            internal void OnDestroy()
            {
#if !DUMMY
                // Log.Info("OnDestroy, windowName: " + windowName + ", lockName: " + lockName + ", weLockedEditorInputs: " + weLockedEditorInputs.ToString() + ",  weLockedFlightInputs: " + weLockedFlightInputs.ToString());
                winList.Remove(id);
                if (lockName != null)
                {
                    if (HighLogic.LoadedSceneIsEditor && EditorLogic.fetch != null)
                        EditorLogic.fetch.Unlock(lockName);
                    else
                        InputLockManager.RemoveControlLock(lockName);
                }
                if (EditorLogic.fetch != null && weLockedEditorInputs)
                {
                    //EditorLogic.fetch.Unlock(lockName);
                    weLockedEditorInputs = false;
                    DecrementBlockerCnt();
                }
                if (weLockedFlightInputs)
                {
                    //InputLockManager.RemoveControlLock(lockName);
                    weLockedFlightInputs = false;
                }
#endif
            }
        }
#endif
        // Removes every lock CTB holds for its windows and resets the bookkeeping.
        // Called on a scene change and when the focus mode changes, so no window keeps
        // weLockedEditorInputs/weLockedFlightInputs set while its lock is gone (which made
        // activeBlockerCnt go negative).
        internal static void ResetAllLocks()
        {
#if !DUMMY
            foreach (CTBWin w in winList.Values)
            {
                if (w.lockName != null && (w.weLockedEditorInputs || w.weLockedFlightInputs))
                {
                    if (EditorLogic.fetch != null)
                        EditorLogic.fetch.Unlock(w.lockName);
                    InputLockManager.RemoveControlLock(w.lockName);
                }
                w.weLockedEditorInputs = false;
                w.weLockedFlightInputs = false;
            }
            FocusLock.focusLockDict.Clear();
            CTBWin.activeBlockerCnt = 0;
#endif
        }

        // The lock name is derived from the window id, not from the title: two windows
        // with the same title (or GUIContent titles) would otherwise share one lock, and
        // one window would free the lock the other one just set.
        internal static string LockNameFor(int id)
        {
            return LOCK_PREFIX + id;
        }
        internal const string LOCK_PREFIX = "ClickThroughBlocker_";
        internal const string UNIVERSAL_LOCK_ID = "CTB_universal_IMGUI";

        // Public API for other mods.

        /// <summary>
        /// True when a window gets the focus by clicking on it (Focus-Follows-Click).
        /// </summary>
        public static bool FocusFollowsClick { get { return ClearInputLocks.focusFollowsclick; } }

        /// <summary>
        /// True when a window gets the focus by moving the mouse over it (Focus-Follows-Mouse).
        /// </summary>
        public static bool FocusFollowsMouse { get { return !ClearInputLocks.focusFollowsclick; } }

        /// <summary>
        /// True while CTB holds the input lock for the window with this id, in the active focus mode.
        /// Only for windows drawn through ClickThruBlocker, in the editor, flight, map view,
        /// Space Center and tracking station.
        /// Where two windows overlap, both can have the focus at the same time.
        /// </summary>
        /// <param name="id">The id passed to GUIWindow, GUILayoutWindow or GUIModalWindow</param>
        public static bool IsWindowFocused(int id)
        {
#if DUMMY
            return false;
#else
            CTBWin w;
            return winList.TryGetValue(id, out w) && (w.weLockedEditorInputs || w.weLockedFlightInputs);
#endif
        }

        // This is outside the UpdateList method for runtime optimization
        static CTBWin win = null;
        private static Rect UpdateList(int id, Rect rect, string text)
        {
#if !DUMMY
            // For the mouse wheel, which is blocked over every CTB window.
            IMGUIWindowTracker.RecordScreenSpace(rect, true);
            win = null;
            if (!winList.TryGetValue(id, out win))
            {
                win = new CTBWin(id, rect, text, LockNameFor(id));
                winList.Add(id, win);
            }

            if (HighLogic.LoadedSceneIsEditor)
            {
                win.PreventEditorClickthrough(rect);
                win.lastUpdated = CBTGlobalMonitor.globalTimeTics; // Planetarium.GetUniversalTime();
            }
            else
                win.lastUpdated = CBTGlobalMonitor.globalTimeTics;
            if (HighLogic.LoadedSceneIsFlight || HighLogic.LoadedSceneHasPlanetarium)
                win.PreventInFlightClickthrough(rect);

#endif
            return rect;
        }

        // Returns true when the cursor is over any IMGUI window drawn this frame.
        // The set of rects is populated from Harmony postfixes on every
        // GUILayout.Window / GUI.Window overload (see HarmonyPatches.cs), so this
        // covers both CTB-wrapped windows and plain mod windows that haven't adopted
        // CTB (MechJeb, etc.). Used by the click-blocking Harmony patches.
        public static bool MouseOverAnyWindow()
        {
#if DUMMY
            return false;
#else
            return IMGUIWindowTracker.MouseOverAnyWindow();
#endif
        }

        // This is outside all the GuiLayoutWindow methods for runtime optimization
        static Rect r;
        public static Rect GUILayoutWindow(int id, Rect screenRect, GUI.WindowFunction func, string text, GUIStyle style, params GUILayoutOption[] options)
        {
            r = GUILayout.Window(id, screenRect, func, text, style, options);

            return UpdateList(id, r, text);
        }

        public static Rect GUILayoutWindow(int id, Rect screenRect, GUI.WindowFunction func, string text, params GUILayoutOption[] options)
        {
            r = GUILayout.Window(id, screenRect, func, text, options);

            return UpdateList(id, r, text);
        }

        public static Rect GUILayoutWindow(int id, Rect screenRect, GUI.WindowFunction func, GUIContent content, params GUILayoutOption[] options)
        {
            r = GUILayout.Window(id, screenRect, func, content, options);

            return UpdateList(id, r, id.ToString());
        }

        public static Rect GUILayoutWindow(int id, Rect screenRect, GUI.WindowFunction func, Texture image, params GUILayoutOption[] options)
        {
            r = GUILayout.Window(id, screenRect, func, image, options);

            return UpdateList(id, r, id.ToString());
        }

        public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, Texture image, GUIStyle style)
        {
            r = GUI.Window(id, clientRect, func, image, style);

            return UpdateList(id, r, id.ToString());
        }
        public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, string text, GUIStyle style)
        {
            r = GUI.Window(id, clientRect, func, text, style);

            return UpdateList(id, r, text);
        }
        public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, GUIContent content)
        {
            r = GUI.Window(id, clientRect, func, content);

            return UpdateList(id, r, id.ToString());

        }
        public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, Texture image)
        {
            r = GUI.Window(id, clientRect, func, image);

            return UpdateList(id, r, id.ToString());

        }
        public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, string text)
        {
            r = GUI.Window(id, clientRect, func, text);

            return UpdateList(id, r, text);
        }
        public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, GUIContent title, GUIStyle style)
        {
            r = GUI.Window(id, clientRect, func, title, style);

            return UpdateList(id, r, title != null ? title.text : id.ToString());
        }

        public static Rect GUILayoutWindow(int id, Rect screenRect, UnityEngine.GUI.WindowFunction func, Texture image, GUIStyle style, params GUILayoutOption[] options)
        {
            r = GUILayout.Window(id, screenRect, func, image, style, options);
            return UpdateList(id, r, id.ToString());
        }
        public static Rect GUILayoutWindow(int id, Rect screenRect, UnityEngine.GUI.WindowFunction func, GUIContent content, GUIStyle style, params GUILayoutOption[] options)
        {
            r = GUILayout.Window(id, screenRect, func, content, style, options);
            return UpdateList(id, r, id.ToString());
        }

        public static Rect GUIModalWindow(int id, Rect clientRect, UnityEngine.GUI.WindowFunction func, string text)
        {
            r = GUI.ModalWindow(id, clientRect, func, text);
            return UpdateList(id, r, id.ToString());
        }
        public static Rect GUIModalWindow(int id, Rect clientRect, UnityEngine.GUI.WindowFunction func, Texture image)
        {
            r = GUI.ModalWindow(id, clientRect, func, image);
            return UpdateList(id, r, id.ToString());
        }
        public static Rect GUIModalWindow(int id, Rect clientRect, UnityEngine.GUI.WindowFunction func, GUIContent content)
        {
            r = GUI.ModalWindow(id, clientRect, func, content);
            return UpdateList(id, r, id.ToString());
        }
        public static Rect GUIModalWindow(int id, Rect clientRect, UnityEngine.GUI.WindowFunction func, string text, GUIStyle style)
        {
            r = GUI.ModalWindow(id, clientRect, func, text, style);
            return UpdateList(id, r, id.ToString());
        }
        public static Rect GUIModalWindow(int id, Rect clientRect, UnityEngine.GUI.WindowFunction func, Texture image, GUIStyle style)
        {
            r = GUI.ModalWindow(id, clientRect, func, image, style);
            return UpdateList(id, r, id.ToString());
        }
        public static Rect GUIModalWindow(int id, Rect clientRect, UnityEngine.GUI.WindowFunction func, GUIContent content, GUIStyle style)
        {
            r = GUI.ModalWindow(id, clientRect, func, content, style);
            return UpdateList(id, r, id.ToString());
        }



#if false

        static bool fieldHasFocus()
        {
            GameObject obj;
            bool inputFieldIsFocused;
            // First check for a text field ???
            // Ignore keystrokes when a text field has focus (e.g. part search, craft title box)
            obj = EventSystem.current.currentSelectedGameObject;
            inputFieldIsFocused = (obj != null && obj.GetComponent<InputField>() != null && obj.GetComponent<InputField>().isFocused);
            //if (inputFieldIsFocused)
                //return false;

            //inputFieldIsFocused = (inputObj != null && inputObj.GetComponent<InputField>() != null && inputObj.GetComponent<InputField>().isFocused);

            return inputFieldIsFocused;
        }

        // GUI.TextArea
        public static string GUITextArea(Rect position, string text)
        {
            string t = text;
            text = GUI.TextArea(position, text);
            if (!fieldHasFocus())
                return t;
            return text;
        }

        public static string GUITextArea(Rect position, string text, int maxLength)
        {
            string t = text;
            text = GUI.TextArea(position, text, maxLength);
            if (!fieldHasFocus())
                return t;
            return text;
        }

        public static string GUITextArea(Rect position, string text, GUIStyle style)
        {
            string t = text;
            text = GUI.TextArea(position, text, style);
            if (!fieldHasFocus())
                return t;
            return text;
        }

        public static string GUITextArea(Rect position, string text, int maxLength, GUIStyle style)
        {
            string t = text;
            text = GUI.TextArea(position, text, maxLength, style);
            if (!fieldHasFocus())
                return t;
            return text;
        }

        // GUI.TextField
        public static string GUITextField(Rect position, string text, GUIStyle style)
        {
            string t = text;
            text = GUI.TextField(position, text, style);
            if (!fieldHasFocus())
                return t;
            return text;
        }

        public static string GUITextField(Rect position, string text, int maxLength)
        {
            string t = text;
            text = GUI.TextField(position, text, maxLength);
            if (!fieldHasFocus())
                return t;
            return text;
        }

        public static string GUITextField(Rect position, string text)
        {
            string t = text;
            text = GUI.TextField(position, text);
            if (!fieldHasFocus())
                return t;
            return text;
        }

        public static string GUITextField(Rect position, string text, int maxLength, GUIStyle style)
        {
            string t = text;
            text = GUI.TextField(position, text, maxLength, style);
            if (!fieldHasFocus())
                return t;
            return text;
        }

        // GUILayout.TextArea

        public static string GUILayoutTextArea(string text, int maxLength, GUIStyle style, params GUILayoutOption[] options)
        {
            string t = text;
            text = GUILayout.TextArea(text, maxLength, style, options);
            if (!fieldHasFocus())
                return t;
            return text;
        }

        public static string GUILayoutTextArea(string text, GUIStyle style, params GUILayoutOption[] options)
        {
            string t = text;
            text = GUILayout.TextArea(text, style, options);
            if (!fieldHasFocus())
                return t;
            return text;
        }

        public static string GUILayoutTextArea(string text, int maxLength, params GUILayoutOption[] options)
        {
            string t = text;
            text = GUILayout.TextArea(text, maxLength, options);
            if (!fieldHasFocus())
                return t;
            return text;
        }

        public static string GUILayoutTextArea(string text, params GUILayoutOption[] options)
        {
            string t = text;
            text = GUILayout.TextArea(text, options);
            if (!fieldHasFocus())
                return t;
            return text;
        }

        // GUILayout.TextField

        public static string GUILayoutTextField(string text, int maxLength, GUIStyle style, params GUILayoutOption[] options)
        {
            string t = text;
            text = GUILayout.TextField(text, maxLength, style, options);
            if (!fieldHasFocus())
                return t;
            return text;
        }

        public static string GUILayoutTextField(string text, GUIStyle style, params GUILayoutOption[] options)
        {
            string t = text;
            text = GUILayout.TextField(text, style, options);
            if (!fieldHasFocus())
                return t;
            return text;
        }

        public static string GUILayoutTextField(string text, int maxLength, params GUILayoutOption[] options)
        {
            string t = text;
            text = GUILayout.TextField(text, maxLength, options);
            if (!fieldHasFocus())
                return t;
            return text;
        }

        public static string GUILayoutTextField(string text, params GUILayoutOption[] options)
        {
            string t = text;
            text = GUILayout.TextField(text, options);
            if (!fieldHasFocus())
                return t;
            return text;
        }
#endif
    }
}
