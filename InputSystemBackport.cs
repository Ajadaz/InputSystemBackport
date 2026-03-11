namespace InputSystemBackport;

using InControl;
using Modding;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEngine;

public class InputSystemBackport : Mod
{
    // https://github.com/hk-modding/api/blob/4f4ff6677034465070429607095501266739586d/Assembly-CSharp/Preloader.cs#L21-L24
    private static string DataPath =>
        Application.platform == RuntimePlatform.OSXPlayer
            ? Path.Combine(Application.dataPath, "Resources", "Data")
            : Application.dataPath;

    private static string ModDataPath => Path.Combine(DataPath, "Managed/Mods/InputSystemBackport");

    private static string ActiveGameManagersPath => Path.Combine(DataPath, "globalgamemanagers");
    private static string ModdedGameManagersPath
    {
        get
        {
            var str = Path.Combine(ModDataPath, "globalgamemanagers");
            switch (Application.platform)
            {
                case RuntimePlatform.WindowsPlayer:
                    str += ".windows";
                    break;
                case RuntimePlatform.OSXPlayer:
                    str += ".macos";
                    break;
                case RuntimePlatform.LinuxPlayer:
                    str += ".linux";
                    break;
                default:
                    throw new NotSupportedException("Current platform is not supported for Input System Backport");
            }
            return str;
        }
    }

    public override void Initialize()
    {
        if (Constants.GAME_VERSION != "1.5.78.11833")
        {
            Log("Incompatible HK version detected, skipping");
            return;
        }

        using var sha1 = SHA1.Create();

        byte[] currentHash;
        using (var stream = File.OpenRead(ActiveGameManagersPath))
        {
            currentHash = sha1.ComputeHash(stream);
        }

        byte[] moddedHash;
        using (var stream = File.OpenRead(ModdedGameManagersPath))
        {
            moddedHash = sha1.ComputeHash(stream);
        }

        if (!currentHash.SequenceEqual(moddedHash))
        {
            Log("Detected unmodded globalgamemanages, replacing");
            File.Copy(ActiveGameManagersPath, ActiveGameManagersPath + ".bak", true);
            File.Copy(ModdedGameManagersPath, ActiveGameManagersPath, true);
            Application.Quit();
        }

        List<InputDeviceManager> deviceManagers = (List<InputDeviceManager>)typeof(InControl.InputManager)
            .GetField("deviceManagers", BindingFlags.NonPublic | BindingFlags.Static)
            .GetValue(null);

        List<InputDevice> devices = (List<InputDevice>)typeof(InControl.InputManager)
            .GetField("devices", BindingFlags.NonPublic | BindingFlags.Static)
            .GetValue(null);

        Log("Device manager count: " + deviceManagers.Count);
        foreach (InputDeviceManager deviceManager in deviceManagers)
        {
            Log(deviceManager);
        }

        var oldInputManagerIdx = deviceManagers.FindIndex(i => i is UnityInputDeviceManager);
        if (oldInputManagerIdx != -1)
        {
            Log("Found old UnityInputDeviceManager, replacing");
            deviceManagers.RemoveAt(oldInputManagerIdx);
            NewUnityInputDeviceManager.Enable();
            Log("NewUnityDeviceManager installed");
            devices.RemoveAll(d => d is UnityInputDevice);
            Log("Removed old unity input devices");
        }
    }

    public override string GetVersion()
    {
        return "1.0.0";
    }
}
