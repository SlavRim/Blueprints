namespace Blueprints;

// An install blueprint that does not point at anything to install yet, for a thing that cannot be built (an ancient
// cryptosleep casket made minifiable by a mod, say): the blueprint is vanilla's, so colonists install it with
// vanilla's work giver and job, once a minified copy of the thing lies around.
//
// Vanilla expects an install blueprint to always have something to install. Until a minified copy is picked
// (Patch_InstallJob), it holds an unspawned placeholder building of the thing instead, which keeps every vanilla
// member that reads it working. The placeholder is never saved: it is made again on load.
public class Blueprint_InstallGhost : Blueprint_Install
{
    private Building? _placeholder;
    private bool _spawning;

    // placed by copying a blueprint, rather than by the player installing a minified thing as in vanilla
    public bool PlacedByMod;

    // nothing picked to install yet
    public bool IsPlaceholder => _placeholder is not null && buildingToReinstall == _placeholder;

    // Make the install blueprint of every minifiable thing that cannot be built one of these. Placing it for a mini
    // that is chosen by the player works as in vanilla.
    public static void Setup()
    {
        foreach (var def in DefDatabase<ThingDef>.AllDefsListForReading)
        {
            if (def.Minifiable && !def.BuildableByPlayer && def.building is not null &&
                def.installBlueprintDef is { } blueprintDef && blueprintDef.thingClass == typeof(Blueprint_Install))
            {
                blueprintDef.thingClass = typeof(Blueprint_InstallGhost);
            }
        }
    }

    public static Blueprint_InstallGhost? Place(ThingDef target, IntVec3 cell, Rot4 rotation, Map map)
    {
        if (target.installBlueprintDef?.thingClass != typeof(Blueprint_InstallGhost))
        {
            return null;
        }

        var ghost = (Blueprint_InstallGhost)ThingMaker.MakeThing(target.installBlueprintDef);
        ghost.PlacedByMod = true;
        ghost.EnsurePlaceholder();
        ghost.SetFactionDirect(Faction.OfPlayer);
        GenSpawn.Spawn(ghost, cell, map, rotation);
        return ghost;
    }

    // Pick the minified thing to install, as when the player chooses one for an install blueprint.
    public void Assign(MinifiedThing mini)
    {
        var lister = Map.listerBuildings;
        lister.DeregisterInstallBlueprint(this);
        SetThingToInstallFromMinified(mini);
        _placeholder = null;
        lister.RegisterInstallBlueprint(this);
    }

    // The minified thing it was waiting for is gone: wait for another.
    public void Unassign()
    {
        var lister = Map.listerBuildings;
        lister.DeregisterInstallBlueprint(this);
        miniToInstall = null;
        buildingToReinstall = null;
        EnsurePlaceholder();
        lister.RegisterInstallBlueprint(this);
    }

    public bool AssignedMiniIsGone => miniToInstall is { } mini && (mini.Destroyed || !mini.SpawnedOrAnyParentSpawned);

    public override void SpawnSetup(Map map, bool respawningAfterLoad)
    {
        EnsurePlaceholder();

        // vanilla destroys an install blueprint whose thing is not on the map, which the placeholder never is
        _spawning = true;
        try
        {
            base.SpawnSetup(map, respawningAfterLoad);
        }
        finally
        {
            _spawning = false;
        }

        if (IsPlaceholder)
        {
            // the selection line to "the building to reinstall" then has no length
            _placeholder!.positionInt = Position;
        }
    }

    public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
    {
        if (_spawning && IsPlaceholder)
        {
            return;
        }

        base.Destroy(mode);
    }

    public override void ExposeData()
    {
        Scribe_Values.Look(ref PlacedByMod, nameof(PlacedByMod));
        if (Scribe.mode == LoadSaveMode.Saving && IsPlaceholder)
        {
            var placeholder = _placeholder;
            buildingToReinstall = null;
            try
            {
                base.ExposeData();
            }
            finally
            {
                buildingToReinstall = placeholder;
            }

            return;
        }

        base.ExposeData();
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            EnsurePlaceholder();
        }
    }

    private void EnsurePlaceholder()
    {
        if (miniToInstall is not null || buildingToReinstall is not null || def.entityDefToBuild is not ThingDef target)
        {
            return;
        }

        _placeholder = (Building)ThingMaker.MakeThing(target, target.MadeFromStuff ? GenStuff.DefaultStuffFor(target) : null);
        buildingToReinstall = _placeholder;
    }
}
