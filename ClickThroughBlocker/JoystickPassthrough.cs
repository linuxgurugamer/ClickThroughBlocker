#if !DUMMY
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ClickThroughFix
{
    // CTB's flight lock has to block the keyboard, but KSP uses the same control locks for the
    // joystick, so a joystick stopped working while a window had the focus. A joystick can't
    // click through a window, so its axes are passed on when CTB is the only one blocking them.
    // Joystick buttons are key bindings and stay blocked.
    //
    // KSP calls OnRawAxisInput after it read (or skipped) its input, and before it adds the trim.
    [KSPAddon(KSPAddon.Startup.Flight, false)]
    internal class JoystickPassthrough : MonoBehaviour
    {
        // FlightInputHandler uses the same value: an idle throttle axis must move this far
        // before it takes over from the keyboard.
        const float THROTTLE_TAKEOVER = 0.25f;

        bool throttleTracked = false;
        bool throttleInControl;
        float lastThrottleAxis;

        void Start()
        {
            FlightInputHandler.OnRawAxisInput += PassAxes;
        }

        void OnDestroy()
        {
            FlightInputHandler.OnRawAxisInput -= PassAxes;
        }

        // The controls that are locked by CTB and by nothing else.
        static ulong LockedByCTBOnly()
        {
            ulong ctb = 0, other = 0;
            foreach (KeyValuePair<string, ulong> l in InputLockManager.lockStack)
            {
                if (l.Key == ClickThruBlocker.UNIVERSAL_LOCK_ID ||
                    l.Key.StartsWith(ClickThruBlocker.LOCK_PREFIX, StringComparison.Ordinal))
                    ctb |= l.Value;
                else
                    other |= l.Value;
            }
            return ctb & ~other;
        }

        static bool IsBound(AxisBinding axis)
        {
            return axis.primary.idTag != "None" || axis.secondary.idTag != "None";
        }

        void PassAxes(FlightCtrlState st)
        {
            ulong locked = LockedByCTBOnly();

            if ((locked & (ulong)ControlTypes.PITCH) != 0)
                st.pitch = GameSettings.AXIS_PITCH.GetAxis();
            if ((locked & (ulong)ControlTypes.ROLL) != 0)
                st.roll = GameSettings.AXIS_ROLL.GetAxis();
            if ((locked & (ulong)ControlTypes.YAW) != 0)
                st.yaw = GameSettings.AXIS_YAW.GetAxis();
            if ((locked & (ulong)ControlTypes.LINEAR) != 0)
            {
                // KSP inverts Y before this callback, X and Z after it.
                st.X = GameSettings.AXIS_TRANSLATE_X.GetAxis();
                st.Y = -GameSettings.AXIS_TRANSLATE_Y.GetAxis();
                st.Z = GameSettings.AXIS_TRANSLATE_Z.GetAxis();
            }
            if ((locked & (ulong)ControlTypes.WHEEL_STEER) != 0)
                st.wheelSteer = GameSettings.AXIS_WHEEL_STEER.GetAxis();
            if ((locked & (ulong)ControlTypes.WHEEL_THROTTLE) != 0)
                st.wheelThrottle = GameSettings.AXIS_WHEEL_THROTTLE.GetAxis();
            if ((locked & (ulong)ControlTypes.CUSTOM_ACTION_GROUPS) != 0)
            {
                int cnt = Math.Min(GameSettings.AXIS_CUSTOM.Length, st.custom_axes.Length);
                for (int i = 0; i < cnt; i++)
                {
                    AxisBinding axis = GameSettings.AXIS_CUSTOM[i].axisBinding;
                    if (IsBound(axis))
                        st.custom_axes[i] = axis.GetAxis();
                }
            }

            if ((locked & (ulong)ControlTypes.THROTTLE) != 0)
                PassThrottle(st);
            else
                throttleTracked = false;
        }

        // mainThrottle and the throttle axis both run from -1 to 1 at this point.
        void PassThrottle(FlightCtrlState st)
        {
            st.mainThrottle = Mathf.Clamp(
                st.mainThrottle + GameSettings.AXIS_THROTTLE_INC.GetAxis() * Time.deltaTime, -1f, 1f);

            float axis = GameSettings.AXIS_THROTTLE.GetAxis();
            if (!throttleTracked)
            {
                throttleTracked = true;
                lastThrottleAxis = axis;
                throttleInControl = Mathf.Abs(st.mainThrottle - axis) < 0.01f;
            }
            else if (throttleInControl ? axis != lastThrottleAxis : Mathf.Abs(axis - lastThrottleAxis) > THROTTLE_TAKEOVER)
            {
                throttleInControl = true;
                lastThrottleAxis = axis;
                st.mainThrottle = axis;
            }
        }
    }
}
#endif
