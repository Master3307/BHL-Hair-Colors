using System;
using System.Collections.Generic;
using System.Linq;
using BattleheartMods;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>Adds more hair colours for all eight hairstyles to the character customizer.</summary>
[BepInPlugin(Guid, "BHL Hair Colors", "1.0.2")]
[BepInDependency(Library.Guid)]
public class HairPlugin : BaseUnityPlugin
{
    public const string Guid = "de.mrkoby07.bhl.haircolors";
    private const string Prefix = "BHLHair/";

    private static Transform shelf;

    // Which colours the customizer steps through. Empty in the tests, which run without BepInEx's settings.
    private static readonly Dictionary<string, ConfigEntry<bool>> Wanted = new Dictionary<string, ConfigEntry<bool>>();

    private void Awake()
    {
        foreach (var name in Enumerable.Range(0, Hair.Count).Select(i => Hair.ColourName(i)).Distinct())
            Wanted[name] = Config.Bind("Colors", name, true, "Offers this color in the customizer. Characters who already have it keep it.");

        // Copies made for the game wait below an inactive object, so nothing in them runs or shows.
        var holder = new GameObject("BHL Hair Colors");
        holder.SetActive(false);
        DontDestroyOnLoad(holder);
        shelf = holder.transform;

        AddHeads();

        // Game types are looked up by name, so building needs no game files.
        var harmony = new Harmony(Info.Metadata.GUID);
        harmony.Patch(AccessTools.Method("Database:load"), postfix: new HarmonyMethod(typeof(HairPlugin), nameof(AfterOldLoad)) { after = new[] { Library.Guid }, priority = Priority.Low });
        harmony.Patch(AccessTools.Method("MotherBrain_FileIO:checkInput"), prefix: Hook(nameof(BeforeClick)), finalizer: Hook(nameof(AfterClick)));
        Logger.LogInfo("Added " + Hair.Count + " hair colours");
    }

    private static HarmonyMethod Hook(string name)
    {
        return new HarmonyMethod(typeof(HairPlugin), name);
    }

    /// <summary>Hands every style in every colour to the library, with a dyed copy of the game's model and portrait.</summary>
    public static void AddHeads()
    {
        for (var i = 0; i < Hair.Count; i++)
        {
            var hair = i;
            Library.AddHead(Guid, Id(i), Hair.StyleOf(i), fields =>
            {
                fields.Field("headName").SetValue(fields.Field("headName").GetValue<string>() + " " + Hair.ColourName(hair));
                // Under a hat, the game takes the model with "_hat" behind its name, and stops for good if there is none.
                Dyed(fields.Field("headModel"), hair, original => MakeHead((GameObject)original, Hair.HeadDye(hair)), "", "_hat");
                Dyed(fields.Field("portrait"), hair, original => Dye.Paint((Texture)original, Hair.PortraitDyes(hair)));
            });
        }
    }

    // Stands in the saves.
    private static string Id(int hair)
    {
        return Hair.StyleOf(hair) + " " + Hair.ColourName(hair);
    }

    private static void Dyed(Traverse field, int hair, Func<Object, Object> dye, params string[] variants)
    {
        var original = field.GetValue<string>();
        var path = Prefix + hair + "/" + original;
        field.SetValue(path);
        foreach (var variant in variants.DefaultIfEmpty(""))
        {
            var ending = variant;
            Library.AddFile(Guid, path + ending, () => dye(Resources.Load(original + ending)));
        }
    }

    /// <summary>
    /// Sorts the heads while the customizer handles a click. The real list has to start with the game's own
    /// heads because saves count on it, so the neat order only exists during the click.
    /// </summary>
    public static void BeforeClick(object __instance, out Array __state)
    {
        __state = null;
        // Page 1 is the customizer. The other pages load and save characters and need the real list.
        if (Traverse.Create(__instance).Field("currentPage").GetValue<int>() != 1) return;

        var database = Traverse.Create(__instance).Field("DB");
        __state = (Array)database.Field("heads").GetValue();
        Show(database, __state, Sorted(__state, database.Field("playerHead").GetValue<int>()));
    }

    public static void AfterClick(object __instance, Array __state)
    {
        if (__state == null) return;
        var database = Traverse.Create(__instance).Field("DB");
        Show(database, (Array)database.Field("heads").GetValue(), __state);
    }

    // Swaps the list and keeps the chosen head.
    private static void Show(Traverse database, Array from, Array to)
    {
        var head = database.Field("playerHead");
        head.SetValue(Array.IndexOf(to, from.GetValue(head.GetValue<int>())));
        database.Field("heads").SetValue(to);
    }

    /// <summary>Each gender's heads start with the one the game picks first, the colours before it follow at the end of the round.</summary>
    public static Array Sorted(Array heads, int current = -1)
    {
        var order = new List<int>();
        var numbers = Enumerable.Range(0, Hair.Count).Select(i => Library.HeadNumber(Guid, Id(i))).ToArray();
        var hidden = Enumerable.Range(0, Hair.Count).Where(i => Wanted.ContainsKey(Hair.ColourName(i)) && !Wanted[Hair.ColourName(i)].Value).Select(i => numbers[i]).ToList();
        // Heads of other mods come after ours.
        var others = Enumerable.Range(Library.GameHeads, heads.Length - Library.GameHeads).Except(numbers).ToArray();
        foreach (var male in new[] { true, false })
        {
            var row = Hair.InOrder(Library.GameHeads).Select(i => i < Library.GameHeads ? i : numbers[i - Library.GameHeads]).Concat(others)
                .Where(i => i >= 0 && Traverse.Create(heads.GetValue(i)).Field("male").GetValue<bool>() == male)
                .Where(i => i == current || !hidden.Contains(i)).ToList();
            var first = row.IndexOf(row.Min());
            order.AddRange(row.Skip(first).Concat(row.Take(first)));
        }

        var sorted = Array.CreateInstance(heads.GetType().GetElementType(), order.Count);
        for (var i = 0; i < order.Count; i++) sorted.SetValue(heads.GetValue(order[i]), i);
        return sorted;
    }

    /// <summary>Test versions before the library kept the head as extra zeros in front of another number. The next save has it by name.</summary>
    public static void AfterOldLoad(object __instance, int whichSlot)
    {
        var mark = whichSlot == 0 ? 0 : OldSave.Mark(PlayerPrefs.GetString("Data" + whichSlot), 2, 17);
        var head = mark > 0 && mark <= Hair.Count ? Library.HeadNumber(Guid, Id(mark - 1)) : -1;
        if (head >= 0) Traverse.Create(__instance).Field("playerHead").SetValue(head);
    }

    private static GameObject MakeHead(GameObject original, Dye dye)
    {
        var head = Instantiate(original, shelf);
        var renderer = head.GetComponentInChildren<Renderer>(true);
        var material = new Material(renderer.sharedMaterial) { hideFlags = HideFlags.DontUnloadUnusedAsset };
        material.mainTexture = Dye.Paint(material.mainTexture, dye);
        renderer.sharedMaterial = material;
        return head;
    }
}
