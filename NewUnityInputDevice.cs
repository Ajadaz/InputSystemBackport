using System;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Switch;
using UnityEngine.InputSystem.XInput;

namespace InControl
{
    public class NewUnityInputDevice : InputDevice
    {
        public NewUnityInputDevice(Gamepad unityGamepad)
        {
            this.UnityGamepad = unityGamepad;
            base.SortOrder = unityGamepad.deviceId;
            base.DeviceClass = InputDeviceClass.Controller;
            base.DeviceStyle = NewUnityInputDevice.DetectDeviceStyle(unityGamepad);
            this.leftCommandControl = base.DeviceStyle.LeftCommandControl();
            this.rightCommandControl = base.DeviceStyle.RightCommandControl();
            base.Name = unityGamepad.displayName;
            base.Meta = unityGamepad.displayName;
            base.AddControl(InputControlType.LeftStickLeft, "Left Stick Left", 0.2f, 0.9f);
            base.AddControl(InputControlType.LeftStickRight, "Left Stick Right", 0.2f, 0.9f);
            base.AddControl(InputControlType.LeftStickUp, "Left Stick Up", 0.2f, 0.9f);
            base.AddControl(InputControlType.LeftStickDown, "Left Stick Down", 0.2f, 0.9f);
            base.AddControl(InputControlType.RightStickLeft, "Right Stick Left", 0.2f, 0.9f);
            base.AddControl(InputControlType.RightStickRight, "Right Stick Right", 0.2f, 0.9f);
            base.AddControl(InputControlType.RightStickUp, "Right Stick Up", 0.2f, 0.9f);
            base.AddControl(InputControlType.RightStickDown, "Right Stick Down", 0.2f, 0.9f);
            base.AddControl(InputControlType.LeftTrigger, unityGamepad.leftTrigger.displayName, 0.2f, 0.9f);
            base.AddControl(InputControlType.RightTrigger, unityGamepad.rightTrigger.displayName, 0.2f, 0.9f);
            base.AddControl(InputControlType.DPadUp, "DPad Up", 0.2f, 0.9f);
            base.AddControl(InputControlType.DPadDown, "DPad Down", 0.2f, 0.9f);
            base.AddControl(InputControlType.DPadLeft, "DPad Left", 0.2f, 0.9f);
            base.AddControl(InputControlType.DPadRight, "DPad Right", 0.2f, 0.9f);
            base.AddControl(this.isNintendoLayout ? InputControlType.Action2 : InputControlType.Action1, unityGamepad.buttonWest.displayName);
            base.AddControl(this.isNintendoLayout ? InputControlType.Action1 : InputControlType.Action2, unityGamepad.buttonNorth.displayName);
            base.AddControl(this.isNintendoLayout ? InputControlType.Action4 : InputControlType.Action3, unityGamepad.buttonEast.displayName);
            base.AddControl(this.isNintendoLayout ? InputControlType.Action3 : InputControlType.Action4, unityGamepad.buttonSouth.displayName);
            base.AddControl(InputControlType.LeftBumper, unityGamepad.leftShoulder.displayName);
            base.AddControl(InputControlType.RightBumper, unityGamepad.rightShoulder.displayName);
            base.AddControl(InputControlType.LeftStickButton, unityGamepad.leftStickButton.displayName);
            base.AddControl(InputControlType.RightStickButton, unityGamepad.rightStickButton.displayName);
            base.AddControl(this.leftCommandControl, unityGamepad.selectButton.displayName);
            base.AddControl(this.rightCommandControl, unityGamepad.startButton.displayName);
            DualShockGamepad dualShockGamepad = unityGamepad as DualShockGamepad;
            if (dualShockGamepad != null)
            {
                base.AddControl(InputControlType.TouchPadButton, dualShockGamepad.touchpadButton.displayName);
            }
        }

        public override void Update(ulong updateTick, float deltaTime)
        {
            base.UpdateLeftStickWithValue(this.UnityGamepad.leftStick.ReadUnprocessedValue(), updateTick, deltaTime);
            base.UpdateRightStickWithValue(this.UnityGamepad.rightStick.ReadUnprocessedValue(), updateTick, deltaTime);
            base.UpdateWithValue(InputControlType.LeftTrigger, this.UnityGamepad.leftTrigger.ReadUnprocessedValue(), updateTick, deltaTime);
            base.UpdateWithValue(InputControlType.RightTrigger, this.UnityGamepad.rightTrigger.ReadUnprocessedValue(), updateTick, deltaTime);
            base.UpdateWithState(InputControlType.DPadUp, this.UnityGamepad.dpad.up.isPressed, updateTick, updateTick);
            base.UpdateWithState(InputControlType.DPadDown, this.UnityGamepad.dpad.down.isPressed, updateTick, updateTick);
            base.UpdateWithState(InputControlType.DPadLeft, this.UnityGamepad.dpad.left.isPressed, updateTick, updateTick);
            base.UpdateWithState(InputControlType.DPadRight, this.UnityGamepad.dpad.right.isPressed, updateTick, updateTick);
            base.UpdateWithState(this.isNintendoLayout ? InputControlType.Action2 : InputControlType.Action1, this.UnityGamepad.buttonSouth.isPressed, updateTick, updateTick);
            base.UpdateWithState(this.isNintendoLayout ? InputControlType.Action1 : InputControlType.Action2, this.UnityGamepad.buttonEast.isPressed, updateTick, updateTick);
            base.UpdateWithState(this.isNintendoLayout ? InputControlType.Action4 : InputControlType.Action3, this.UnityGamepad.buttonWest.isPressed, updateTick, updateTick);
            base.UpdateWithState(this.isNintendoLayout ? InputControlType.Action3 : InputControlType.Action4, this.UnityGamepad.buttonNorth.isPressed, updateTick, updateTick);
            base.UpdateWithState(InputControlType.LeftBumper, this.UnityGamepad.leftShoulder.isPressed, updateTick, updateTick);
            base.UpdateWithState(InputControlType.RightBumper, this.UnityGamepad.rightShoulder.isPressed, updateTick, updateTick);
            base.UpdateWithState(InputControlType.LeftStickButton, this.UnityGamepad.leftStickButton.isPressed, updateTick, updateTick);
            base.UpdateWithState(InputControlType.RightStickButton, this.UnityGamepad.rightStickButton.isPressed, updateTick, updateTick);
            base.UpdateWithState(this.leftCommandControl, this.UnityGamepad.selectButton.isPressed, updateTick, updateTick);
            base.UpdateWithState(this.rightCommandControl, this.UnityGamepad.startButton.isPressed, updateTick, updateTick);
            DualShockGamepad dualShockGamepad = this.UnityGamepad as DualShockGamepad;
            if (dualShockGamepad != null)
            {
                base.UpdateWithState(InputControlType.TouchPadButton, dualShockGamepad.touchpadButton.isPressed, updateTick, updateTick);
            }
        }

        public override void Vibrate(float leftMotor, float rightMotor)
        {
            if (!base.IsAttached)
            {
                return;
            }
            this.UnityGamepad.SetMotorSpeeds(leftMotor, rightMotor);
        }

        private static InputDeviceStyle DetectDeviceStyle(UnityEngine.InputSystem.InputDevice unityDevice)
        {
            if (unityDevice is XInputController)
            {
                return InputDeviceStyle.XboxOne;
            }
            if (unityDevice is DualSenseGamepadHID)
            {
                return InputDeviceStyle.PlayStation5;
            }
            if (unityDevice is DualShockGamepad)
            {
                return InputDeviceStyle.PlayStation4;
            }
            if (!(unityDevice is SwitchProControllerHID))
            {
                return InputDeviceStyle.Unknown;
            }
            return InputDeviceStyle.NintendoSwitch;
        }

        public readonly Gamepad UnityGamepad;
        private readonly InputControlType leftCommandControl;
        private readonly InputControlType rightCommandControl;

        private const float lowerDeadZone = 0.2f;
        private const float upperDeadZone = 0.9f;

        private readonly bool isNintendoLayout;

    }
}
