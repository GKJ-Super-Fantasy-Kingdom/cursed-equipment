using BepInEx;
using HarmonyLib;
using SuperFantasyKingdom;
using UnityEngine;

namespace CursedEquipment
{
    [BepInPlugin("gkj.sfk.cursedequipment", "Cursed Equipment", "0.2.8")]
    public sealed class Plugin : BaseUnityPlugin
    {
        private Harmony patches;

        private void Awake()
        {
            const string testedGameVersion = "0.8.071";
            var runningGameVersion = UnityEngine.Application.version;
            if (!System.Version.TryParse(runningGameVersion, out var gameVersion) ||
                gameVersion > new System.Version(testedGameVersion))
            {
                Logger.LogWarning($"Super Fantasy Kingdom {runningGameVersion} is untested for this mod. " +
                    $"Last tested on {testedGameVersion}. If you encounter an issue while playing with this mod, report it at https://github.com/GKJ-Super-Fantasy-Kingdom/cursed-equipment/issues");
            }

            patches = new Harmony("gkj.sfk.cursedequipment");
            try
            {
                patches.PatchAll(typeof(Plugin).Assembly);
                if (AddressablesManager.Instance != null)
                    Catalog.Register(AddressablesManager.Instance);
                Logger.LogInfo($"Cursed Equipment {Info.Metadata.Version} loaded.");
            }
            catch
            {
                patches.UnpatchSelf();
                throw;
            }
        }

        private void Update()
        {
            Arsenal.Now = Time.time;
            Chalice.Tick(Arsenal.Now);
        }

        private void OnDestroy()
        {
            Chalice.Clear();
            patches?.UnpatchSelf();
        }
    }
}
