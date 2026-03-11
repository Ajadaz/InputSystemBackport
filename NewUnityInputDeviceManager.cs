using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace InControl
{
    public class NewUnityInputDeviceManager : InputDeviceManager
    {
        public NewUnityInputDeviceManager()
        {
            foreach (UnityEngine.InputSystem.InputDevice unityDevice in InputSystem.devices)
            {
                this.AttachDevice(unityDevice);
            }
            InputSystem.onDeviceChange -= this.OnInputSystemOnDeviceChange;
            InputSystem.onDeviceChange += this.OnInputSystemOnDeviceChange;
        }

        private void OnInputSystemOnDeviceChange(UnityEngine.InputSystem.InputDevice unityDevice, InputDeviceChange inputDeviceChange)
        {
            if (inputDeviceChange == InputDeviceChange.Added)
            {
                this.AttachDevice(unityDevice);
                return;
            }
            if (inputDeviceChange != InputDeviceChange.Removed)
            {
                return;
            }
            this.DetachDevice(unityDevice);
        }

        public override void Update(ulong updateTick, float deltaTime)
        {
        }

        private void AttachDevice(UnityEngine.InputSystem.InputDevice unityDevice)
        {
            Gamepad gamepad = unityDevice as Gamepad;
            if (gamepad != null)
            {
                if (this.internalDevices.ContainsKey(unityDevice.deviceId))
                {
                    return;
                }
                NewUnityInputDevice newUnityInputDevice = new NewUnityInputDevice(gamepad);
                this.internalDevices.Add(unityDevice.deviceId, newUnityInputDevice);
                InputManager.AttachDevice(newUnityInputDevice);
            }
        }

        private void DetachDevice(UnityEngine.InputSystem.InputDevice unityDevice)
        {
            NewUnityInputDevice inputDevice;
            if (this.internalDevices.TryGetValue(unityDevice.deviceId, out inputDevice))
            {
                this.internalDevices.Remove(unityDevice.deviceId);
                InputManager.DetachDevice(inputDevice);
            }
        }

        internal static bool Enable()
        {
            InputManager.AddDeviceManager<NewUnityInputDeviceManager>();
            return true;
        }

        private readonly Dictionary<int, NewUnityInputDevice> internalDevices = new Dictionary<int, NewUnityInputDevice>();
    }
}
