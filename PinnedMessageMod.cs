using BepInEx;
using BepInEx.IL2CPP;
using HarmonyLib;
using UnityEngine;
using InnerNet;

namespace PinnedMessageMod
{
    [BepInPlugin("com.yourname.pinnedmessage", "Pinned Message Mod", "1.0.0")]
    [BepInProcess("Among Us.exe")]
    public class PinnedMessagePlugin : BasePlugin
    {
        public Harmony Harmony { get; } = new Harmony("com.yourname.pinnedmessage");

        public const string PinnedText = "0 cd lobby! Rules: no self reports, no spawn killing, thats it! have fun.";
        
        private static bool isTimerActive = false;
        private static float cooldownTimer = 0f;
        private const float CooldownDuration = 2.5f;

        public override void Load()
        {
            Harmony.PatchAll();
        }

        // Triggered whenever a new player joins the room
        [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnPlayerJoined))]
        public static class PlayerJoinedPatch
        {
            public static void Postfix(ClientData client)
            {
                // Only reset the timer if we are the host in a lobby
                if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost) return;
                if (LobbyBehaviour.Instance == null) return;

                // Reset the 2.5-second timer every time someone joins
                cooldownTimer = 0f;
                isTimerActive = true;
            }
        }

        // Updates the cooldown logic frame-by-frame
        [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.Update))]
        public static class ChatTimerPatch
        {
            public static void Postfix()
            {
                if (!isTimerActive) return;
                if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost) return;

                cooldownTimer += Time.deltaTime;

                // Sends the message only after 2.5 seconds of no new joins
                if (cooldownTimer >= CooldownDuration)
                {
                    isTimerActive = false;
                    SendPinnedMessage();
                }
            }
        }

        public static void SendPinnedMessage()
        {
            if (PlayerControl.LocalPlayer != null)
            {
                PlayerControl.LocalPlayer.RpcSendChat(PinnedText);
            }
        }
    }
}
