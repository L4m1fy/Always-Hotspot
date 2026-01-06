/*
 * ============================================================================
 * 
 *    ##:::::::'##::::::::'##::::'##::::'##:::'########:'##:::'##:
 *    ##::::::: ##:::'##:: ###::'###::'####::: ##.....::. ##:'##::
 *    ##::::::: ##::: ##:: ####'####::.. ##::: ##::::::::. ####:::
 *    ##::::::: ##::: ##:: ## ### ##:::: ##::: ######:::::. ##::::
 *    ##::::::: #########: ##. #: ##:::: ##::: ##...::::::: ##::::
 *    ##:::::::...... ##:: ##:.:: ##:::: ##::: ##:::::::::: ##::::
 *    ########::::::: ##:: ##:::: ##::'######: ##:::::::::: ##::::
 *    ........::::::::..:::..:::::..:::......::..:::::::::::..::::
 * 
 * ============================================================================
 * 
 *                  [ Always Hotspot - by L4m1fy - v1.0.0 ]
 * 
 * ============================================================================
 * 
 * DISCLAIMER:
 * This plugin is provided "AS IS" without warranty of any kind, express or
 * implied. Use at your own risk. The author is not responsible for any
 * damage, data loss, or server issues that may occur from using this plugin.
 * Always backup your server before installing new plugins.
 * 
 * ============================================================================
 *
 * LICENSE AND DISTRIBUTION:
 * This plugin is the intellectual property of L4m1fy and is intended for
 * distribution solely by the original creator. All rights are reserved.
 * Unauthorized distribution, modification, or commercial use is strictly
 * prohibited without explicit written permission from the creator.
 *
 * ============================================================================
 * 
 * PERMISSIONS:
 *  - alwayshotspot.use - Always hit resource hotspots

 * ============================================================================
 * 
 * COMMANDS:
 *  - None
 
 * ============================================================================
 * 
 * Author: L4m1fy | Version: 1.0.0
 * 
 * ============================================================================
 */

using System;
using HarmonyLib;
using Oxide.Core;

namespace Oxide.Plugins
{
    [Info("Always Hotspot", "L4m1fy", "1.0.0")]
    [Description("Players with permission always hit resource hotspots")]
    class AlwaysHotspot : RustPlugin
    {
        private const string PermissionUse = "alwayshotspot.use";
        private Harmony _harmony;

        void Init()
        {
            permission.RegisterPermission(PermissionUse, this);
        }

        void OnServerInitialized()
        {
            _harmony = new Harmony("com.alwayshotspot.patch");

            // Patch TreeEntity.DidHitMarker
            var treeMarkerMethod = typeof(TreeEntity).GetMethod("DidHitMarker",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);

            if (treeMarkerMethod != null)
            {
                var prefix = typeof(AlwaysHotspot).GetMethod(nameof(TreeEntity_DidHitMarker_Prefix),
                    System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public);
                _harmony.Patch(treeMarkerMethod, new HarmonyMethod(prefix));
            }

            // Patch OreResourceEntity.OnAttacked
            var oreAttackedMethod = typeof(OreResourceEntity).GetMethod("OnAttacked",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);

            if (oreAttackedMethod != null)
            {
                var prefix2 = typeof(AlwaysHotspot).GetMethod(nameof(OreResourceEntity_OnAttacked_Prefix),
                    System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public);
                _harmony.Patch(oreAttackedMethod, new HarmonyMethod(prefix2));
            }
        }

        void Unload()
        {
            _harmony?.UnpatchAll(_harmony.Id);
        }

        public static bool TreeEntity_DidHitMarker_Prefix(HitInfo info, ref bool __result)
        {
            try
            {
                if (info?.Initiator == null) return true;

                BasePlayer player = info.Initiator as BasePlayer;
                if (player == null) return true;

                var plugin = Interface.Oxide.GetLibrary<Core.Libraries.Plugins>().Find("AlwaysHotspot") as AlwaysHotspot;
                if (plugin == null) return true;

                if (!plugin.permission.UserHasPermission(player.UserIDString, PermissionUse))
                    return true;

                __result = true;
                return false;
            }
            catch
            {
                return true;
            }
        }

        public static bool OreResourceEntity_OnAttacked_Prefix(HitInfo info, OreResourceEntity __instance, ref OreHotSpot ____hotSpot)
        {
            try
            {
                if (info?.Initiator == null) return true;

                BasePlayer player = info.Initiator as BasePlayer;
                if (player == null) return true;

                var plugin = Interface.Oxide.GetLibrary<Core.Libraries.Plugins>().Find("AlwaysHotspot") as AlwaysHotspot;
                if (plugin == null) return true;

                if (!plugin.permission.UserHasPermission(player.UserIDString, PermissionUse))
                    return true;

                if (____hotSpot == null)
                {
                    ____hotSpot = __instance.SpawnBonusSpot(info.HitPositionWorld);
                }

                ____hotSpot.transform.position = info.HitPositionWorld;
                ____hotSpot.SendNetworkUpdateImmediate();
            }
            catch { }

            return true;
        }
    }
}