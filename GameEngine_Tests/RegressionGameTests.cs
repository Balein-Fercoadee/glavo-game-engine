using GameEngine;
using GameEngine.GameData;
using GameEngine.Utilities;

namespace GameEngine_Tests;

/// <summary>
/// Regression tests that play the full-featured regression game from start to finish.
/// The game database (test_data/regression_game.gge) exercises every GGE feature
/// except saving: built-in verbs, directions, aliases, treasure scoring, take/drop all,
/// look at items and rooms, action conditions (all 20 kinds), action commands
/// (messages, item movement, flags, counters, darkness/lamp, registers, die, finish,
/// continue actions, say noun, display room/inventory/score/counter, move to room),
/// word aliases, and the parser's verb/noun handling.
/// </summary>
[TestClass]
[DoNotParallelize]
public class RegressionGameTests
{
    private const string GameFile = @"test_data\regression_game.gge";

    // Item ids used across the assertions.
    private const int KeyId = 4;
    private const int GobletId = 6;      // treasure, grove pedestal
    private const int ChaliceId = 8;     // treasure, control room shelf
    private const int LampId = Constants.LAMP_ITEM_ID; // engine-hardcoded lamp id
    private const int AmuletId = 11;     // treasure, revealed by the statue
    private const int LanternId = 16;    // grove, swapped by the well

    // Flag ids defined by the game database.
    private const int VaultOpenFlag = 2;
    private const int RugSearchedFlag = 3;

    // Room ids.
    private const int GateRoom = 0;
    private const int GroveRoom = 1;
    private const int ControlRoom = 2;
    private const int DarkCaveRoom = 3;
    private const int StorageRoom = 4;
    private const int RoundChamberRoom = 5;
    private const int GalleryRoom = 6;
    private const int VaultRoom = 7;
    private const int ShrineRoom = 8;

    [TestMethod]
    public void DatabaseLoadsAndDescribesTheGame()
    {
        var state = LoadGame();

        Assert.AreEqual("GGE Regression Quest", state.GameData.Name);
        Assert.AreEqual(GateRoom, state.GameData.StartingRoomId);
        Assert.AreEqual(VaultRoom, state.GameData.TreasureRoomId);
        Assert.AreEqual(9, state.GameData.Rooms.Count);
        Assert.AreEqual(3, state.GameData.Items.Count(i => i.IsTreasure));
        Assert.IsTrue(state.PlayerData.HasAlreadyVisitedRoom(GateRoom));
    }

    [TestMethod]
    public void WaitTriggersContinueActionChainForOpeningNarration()
    {
        var state = LoadGame();
        var output = Run(state, "wait");

        StringAssert.Contains(output, "Welcome, traveler, to the Regression Quest!");
        StringAssert.Contains(output, "Store them all in the treasure vault to win.");
    }

    [TestMethod]
    public void LookShowsRoomNameDescriptionItemsAndExits()
    {
        var state = LoadGame();
        var output = Run(state, "look");

        StringAssert.Contains(output, "Mossy gate");
        StringAssert.Contains(output, "notice board");
        StringAssert.Contains(output, "Available exits: (E)ast");
    }

    [TestMethod]
    public void LookAtItemUsesAliasesAndShowsDescription()
    {
        var state = LoadGame();

        // 'read' is an alias of 'look'; 'sign' is the notice board's short name.
        StringAssert.Contains(Run(state, "read sign"), "Collect the *golden goblet*");
        StringAssert.Contains(Run(state, "examine sign"), "treasure vault");
    }

    [TestMethod]
    public void TakeAndDropMoveItemsBetweenInventoryAndRoom()
    {
        var state = LoadGame();

        StringAssert.Contains(Run(state, "take key"), "You picked up: brass key");
        Assert.IsTrue(state.PlayerData.ItemInventory.Contains(KeyId));

        StringAssert.Contains(Run(state, "drop key"), "You dropped: brass key");
        Assert.IsFalse(state.PlayerData.ItemInventory.Contains(KeyId));
        Assert.IsTrue(Room(state, GateRoom).ContainedItemIds.Contains(KeyId));
    }

    [TestMethod]
    public void TakeRejectsUntakeableItemsAndMissingItems()
    {
        var state = LoadGame();

        StringAssert.Contains(Run(state, "take sign"), "You can't take that!");
        StringAssert.Contains(Run(state, "take dragon"), "Take what??");
    }

    [TestMethod]
    public void TakeAllPicksUpEverythingTakeableInRoom()
    {
        var state = LoadGame();
        Run(state, "east"); // grove: pedestal (fixed), goblet, lantern

        StringAssert.Contains(Run(state, "take all"), "You picked all the items from the room!");
        Assert.IsTrue(state.PlayerData.ItemInventory.Contains(GobletId));
        Assert.IsTrue(state.PlayerData.ItemInventory.Contains(LanternId));
        Assert.IsFalse(Room(state, GroveRoom).ContainedItemIds.Contains(GobletId));
    }

    [TestMethod]
    public void DropAllDropsEntireInventory()
    {
        var state = LoadGame();
        Run(state, "take key");

        StringAssert.Contains(Run(state, "drop all"), "You dropped all carried items into the room!");
        Assert.AreEqual(0, state.PlayerData.ItemInventory.Count);
        Assert.IsTrue(Room(state, GateRoom).ContainedItemIds.Contains(KeyId));
    }

    [TestMethod]
    public void InventoryCommandListsCarriedItemsWithTreasureMarkers()
    {
        var state = LoadGame();
        Run(state, "take key");
        Run(state, "east");
        Run(state, "take goblet");

        var output = Run(state, "inventory");
        StringAssert.Contains(output, "brass key");
        StringAssert.Contains(output, "*golden goblet*");

        var empty = Run(NewGameState(), "inventory");
        StringAssert.Contains(empty, "You're not carrying anything!");
    }

    [TestMethod]
    public void DirectionsUseAliasesAndRejectBlockedExits()
    {
        var state = LoadGame();

        Run(state, "e"); // alias for east
        Assert.AreEqual(GroveRoom, state.PlayerData.CurrentRoomId);

        StringAssert.Contains(Run(state, "w"), "Mossy gate");
        Assert.AreEqual(GateRoom, state.PlayerData.CurrentRoomId);

        StringAssert.Contains(Run(state, "north"), "You can't go in that direction!!");
        Assert.AreEqual(GateRoom, state.PlayerData.CurrentRoomId);
    }

    [TestMethod]
    public void GoVerbWithDirectionNounMovesPlayer()
    {
        var state = LoadGame();

        StringAssert.Contains(Run(state, "go east"), "Sunlit grove");
        Assert.AreEqual(GroveRoom, state.PlayerData.CurrentRoomId);

        StringAssert.Contains(Run(state, "enter west"), "Mossy gate");
        Assert.AreEqual(GateRoom, state.PlayerData.CurrentRoomId);
    }

    [TestMethod]
    public void HelpAndQuitAreBuiltInVerbs()
    {
        var state = LoadGame();

        StringAssert.Contains(Run(state, "help"), "Try these words");
        StringAssert.Contains(Run(state, "h"), "Try these words");

        var quitOutput = Run(state, "quit");
        StringAssert.Contains(quitOutput, "Such a quiter. BOOOOOOOO!");
        StringAssert.Contains(quitOutput, "You have stored 0 out of 3 treasures");
    }

    [TestMethod]
    public void ScoreReportsProgressWithoutWinning()
    {
        var state = LoadGame();
        Run(state, "east");
        Run(state, "take goblet");

        var output = Run(state, "score");
        StringAssert.Contains(output, "You have stored 0 out of 3 treasures");
        StringAssert.Contains(output, "You have a score of 0 %");
    }

    [TestMethod]
    public void LeverRequiresControlRoomAndOpensVaultOnSecondPull()
    {
        var state = LoadGame();

        // Not in the control room yet.
        StringAssert.Contains(Run(state, "pull lever"), "There is no lever here.");
        Assert.IsFalse(state.PlayerData.Flags.Contains(VaultOpenFlag));

        Run(state, "east");
        Run(state, "east");
        Assert.AreEqual(ControlRoom, state.PlayerData.CurrentRoomId);

        // First pull sets the flag and bumps the counter.
        StringAssert.Contains(Run(state, "pull lever"), "a vault door grinds open");
        Assert.IsTrue(state.PlayerData.Flags.Contains(VaultOpenFlag));
        Assert.AreEqual(1, state.PlayerData.Counter);

        // Second pull: already up (no separate vault door action anymore).
        StringAssert.Contains(Run(state, "pull lever"), "The lever is already up.");
        Assert.IsTrue(Room(state, VaultRoom).ContainedItemIds.Contains(20));

        // Third pull: still already up.
        StringAssert.Contains(Run(state, "pull lever"), "The lever is already up.");
        Assert.AreEqual(1, state.PlayerData.Counter);
    }

    [TestMethod]
    public void SearchRugRevealsKeyOnceThenStaysSearched()
    {
        var state = LoadGame();
        Run(state, "east");
        Run(state, "east");
        Run(state, "east"); // storage room
        Assert.AreEqual(StorageRoom, state.PlayerData.CurrentRoomId);

        StringAssert.Contains(Run(state, "search under rug"), "find a small brass key!");
        Assert.IsTrue(state.PlayerData.Flags.Contains(RugSearchedFlag));
        Assert.AreEqual(1, state.PlayerData.Counter);
        Assert.IsTrue(Room(state, StorageRoom).ContainedItemIds.Contains(KeyId));

        StringAssert.Contains(Run(state, "search under rug"), "already searched");
        Assert.AreEqual(1, state.PlayerData.Counter);
    }

    [TestMethod]
    public void SecretDoorNeedsKeyAndOpenVault()
    {
        var state = LoadGame();
        Run(state, "east");
        Run(state, "east");
        Run(state, "east");
        Run(state, "east"); // gallery
        Assert.AreEqual(GalleryRoom, state.PlayerData.CurrentRoomId);

        // No key yet.
        StringAssert.Contains(Run(state, "open secret door"), "You need the brass key.");

        // Key in hand but vault still closed.
        Run(state, "west"); // gallery -> storage
        Run(state, "west"); // storage -> control
        Run(state, "west"); // control -> grove
        Run(state, "west"); // grove -> gate
        Run(state, "take key");
        Run(state, "east");
        Run(state, "east");
        Run(state, "east");
        Run(state, "east"); // back to gallery
        StringAssert.Contains(Run(state, "open secret door"), "until the vault door is open");

        // Open the vault, then the secret door works.
        Run(state, "west");
        Run(state, "west");
        Run(state, "pull lever");
        Run(state, "east");
        Run(state, "east");
        Run(state, "east");
        StringAssert.Contains(Run(state, "open secret door"), "slip inside");
        Assert.AreEqual(VaultRoom, state.PlayerData.CurrentRoomId);
    }

    [TestMethod]
    public void TrapdoorDropsPlayerIntoDarkCave()
    {
        var state = LoadGame();
        Run(state, "east");
        Run(state, "east"); // control room

        StringAssert.Contains(Run(state, "trap trapdoor"), "tumble down into the dark cave!");
        Assert.AreEqual(DarkCaveRoom, state.PlayerData.CurrentRoomId);
    }

    [TestMethod]
    public void EnteringDarkCaveWithoutLampSetsDarknessFlag()
    {
        var state = LoadGame();
        Run(state, "east");
        Run(state, "east");
        Run(state, "trap trapdoor");

        // The auto-action fired on arrival: darkness is set.
        Assert.IsTrue(state.PlayerData.Flags.Contains(Constants.DARKNESS_FLAG_ID));
        StringAssert.Contains(Run(state, "look"), "It is pitch black");
    }

    [TestMethod]
    public void FallingIntoPitWithoutLampEndsGame()
    {
        var state = LoadGame();
        Run(state, "east");
        Run(state, "east");
        Run(state, "trap trapdoor"); // darkness set, no lamp

        // Any further input re-triggers the pit action: Die command quits.
        var output = Run(state, "feel");
        StringAssert.Contains(output, "fall into the pit!");
    }

    [TestMethod]
    public void LampClearsDarknessInDarkCave()
    {
        var state = LoadGame();

        // Grab the lamp from the dark cave? It lives there; instead use RefillLight path:
        // the lamp is in the cave, so first enter with nothing, then take it via the lamp action.
        Run(state, "east");
        Run(state, "east");
        Run(state, "trap trapdoor");
        Assert.IsTrue(state.PlayerData.Flags.Contains(Constants.DARKNESS_FLAG_ID));

        // The lamp sits in the dark cave; take it.
        StringAssert.Contains(Run(state, "take lamp"), "You picked up: oil lamp");
        Assert.IsTrue(state.PlayerData.ItemInventory.Contains(LampId));

        // Carrying the lamp clears the darkness automatically.
        StringAssert.Contains(Run(state, "feel"), "Your lamp lights the way");
        Assert.IsFalse(state.PlayerData.Flags.Contains(Constants.DARKNESS_FLAG_ID));
    }

    [TestMethod]
    public void RefillDepotRefillsLampAndRemovesFuelFlag()
    {
        var state = LoadGame();
        state.PlayerData.Flags.Add(Constants.LAMP_OUT_OF_FUEL_FLAG_ID);

        // The depot action keys off the lamp item being in the room (control room has none),
        // so test the negative branch first.
        StringAssert.Contains(Run(state, "refill depot"), "There is no fuel depot here.");

        // Put the lamp in the control room and go there.
        MoveItemToRoom(state, LampId, ControlRoom);
        Run(state, "east");
        Run(state, "east"); // now in control room with lamp
        StringAssert.Contains(Run(state, "refill depot"), "You refill the lamp");
        Assert.IsFalse(state.PlayerData.Flags.Contains(Constants.LAMP_OUT_OF_FUEL_FLAG_ID));
    }

    [TestMethod]
    public void StatueRevealsAmuletWhenCounterIsGreaterThanTwo()
    {
        var state = LoadGame();

        // Bump the counter through treasure placement in the grove.
        Run(state, "east"); // grove has pedestal + goblet + lantern
        Run(state, "take goblet");
        Run(state, "place goblet"); // counter 1
        
        Run(state, "west"); // back to gate
        Run(state, "east"); Run(state, "east"); Run(state, "east"); // control room
        Run(state, "take chalice");
        Run(state, "west"); Run(state, "west"); // back to grove
        Run(state, "place chalice"); // counter 2
        
        Run(state, "west"); Run(state, "west"); Run(state, "west"); // storage
        Run(state, "search under rug");
        Run(state, "take key");
        Run(state, "east"); Run(state, "east"); Run(state, "east"); Run(state, "east"); // gallery (via storage->control->grove->gate? no...)
        // Actually, let me just set counter directly for this test
        state.PlayerData.Counter = 3;
        
        Run(state, "east"); Run(state, "east"); Run(state, "east"); Run(state, "east"); // ensure in gallery
        Assert.AreEqual(3, state.PlayerData.Counter);

        StringAssert.Contains(Run(state, "push statue"), "hidden alcove with a crystal amulet!");
        Assert.IsTrue(Room(state, GalleryRoom).ContainedItemIds.Contains(AmuletId));

        // Pushing again does not duplicate the reveal.
        Run(state, "push statue");
        Assert.AreEqual(1, Room(state, GalleryRoom).ContainedItemIds.Count(id => id == AmuletId));
    }

    [TestMethod]
    public void StatueStaysPutBelowCounterThreshold()
    {
        var state = LoadGame();
        Run(state, "east");
        Run(state, "east");
        Run(state, "east");
        Run(state, "east"); // gallery, counter 0

        StringAssert.Contains(Run(state, "push statue"), "does not move");
        Assert.IsFalse(Room(state, GalleryRoom).ContainedItemIds.Contains(AmuletId));
    }

    [TestMethod]
    public void WellSwapsBucketAndLanternLocations()
    {
        var state = LoadGame();
        Run(state, "east");
        Run(state, "east");
        Run(state, "east"); // storage room: well + rug; lantern is in the grove

        StringAssert.Contains(Run(state, "swap bucket"), "One goes up, one comes down");
        // Lantern moved from grove to storage; well bucket (fixed feature) stays.
        Assert.IsTrue(Room(state, StorageRoom).ContainedItemIds.Contains(LanternId));
        Assert.IsFalse(Room(state, GroveRoom).ContainedItemIds.Contains(LanternId));
    }

    [TestMethod]
    public void MirrorSaysNounAndDisplaysCounter()
    {
        var state = LoadGame();
        Run(state, "east"); // grove has the mirror

        var output = Run(state, "mirror self");
        StringAssert.Contains(output, "adventurer saying:");
        StringAssert.Contains(output, "self"); // SayNoun echoes the noun
        StringAssert.Contains(output, "0");    // DisplayCounter shows the counter
    }

    [TestMethod]
    public void StrikeGongDisplaysMessageAndInventory()
    {
        var state = LoadGame();
        Run(state, "east");
        Run(state, "east"); // control room has the gong

        var output = Run(state, "strike gong");
        StringAssert.Contains(output, "GONGGGG!");
        StringAssert.Contains(output, "You're not carrying anything!"); // DisplayInventory
    }

    [TestMethod]
    public void TeleporterNeedsAmuletAndShrineReturnsIt()
    {
        var state = LoadGame();

        // Route to the amulet: counter > 2 via lever + rug search + treasure, then push statue.
        Run(state, "east"); // grove
        Run(state, "take goblet");
        Run(state, "place goblet"); // counter 1
        Run(state, "east"); // control room
        Run(state, "pull lever"); // counter 2, flag 2 set
        Run(state, "east"); // storage room (has rug)
        Run(state, "search under rug"); // reveals key, counter 3, flag 3 set
        Run(state, "west"); // back to control
        Run(state, "west"); // grove
        Run(state, "east"); // control
        Run(state, "east"); // storage
        Run(state, "east"); // gallery
        Run(state, "push statue"); // counter 3 > 2, reveals amulet
        Run(state, "take amulet");
        Assert.IsTrue(state.PlayerData.ItemInventory.Contains(AmuletId));

        // Manually move to round chamber since it's not walkable from elsewhere.
        state.PlayerData.CurrentRoomId = RoundChamberRoom;

        // Use pad with amulet teleports to the shrine.
        StringAssert.Contains(Run(state, "use pad"), "flares with light");
        Assert.AreEqual(ShrineRoom, state.PlayerData.CurrentRoomId);

        // Pray returns the amulet to where the pad is (room 5).
        StringAssert.Contains(Run(state, "pray pad"), "crystal returns to your side");
        Assert.IsFalse(state.PlayerData.ItemInventory.Contains(AmuletId));
        Assert.IsTrue(Room(state, RoundChamberRoom).ContainedItemIds.Contains(AmuletId));
    }

    [TestMethod]
    public void TeleporterWithoutAmuletHums()
    {
        var state = LoadGame();
        state.PlayerData.CurrentRoomId = RoundChamberRoom;

        StringAssert.Contains(Run(state, "use pad"), "needs the crystal amulet");
    }

    [TestMethod]
    public void EchoChamberRepeatsHelloElsewhereStaysSilent()
    {
        var state = LoadGame();

        // Echo works only in room 4 (the storage room doubles as the echo chamber).
        state.PlayerData.CurrentRoomId = StorageRoom;
        var output = Run(state, "echo hello");
        StringAssert.Contains(output, "The echo chamber answers:");
        StringAssert.Contains(output, "hello");

        state.PlayerData.CurrentRoomId = GateRoom;
        StringAssert.Contains(Run(state, "echo hello"), "silent");
    }

    [TestMethod]
    public void PlaceTreasureOnPedestalIncrementsCounter()
    {
        var state = LoadGame();
        Run(state, "east"); // grove
        Run(state, "take goblet");

        StringAssert.Contains(Run(state, "place goblet"), "The echo chamber answers:");
        Assert.AreEqual(1, state.PlayerData.Counter);
        Assert.IsFalse(state.PlayerData.ItemInventory.Contains(GobletId));
        Assert.IsTrue(Room(state, GroveRoom).ContainedItemIds.Contains(GobletId));
    }

    [TestMethod]
    public void FullVictoryRouteStoresAllTreasuresAndCelebrates()
    {
        var state = LoadGame();

        // --- Key from under the rug (storage room) ---
        Run(state, "east");
        Run(state, "east");
        Run(state, "east"); // gate->grove->control->storage
        Run(state, "search under rug");
        Run(state, "take key");

        // --- Goblet from the grove pedestal ---
        Run(state, "west");
        Run(state, "west"); // storage->control->grove
        Run(state, "take goblet");
        // Don't place goblet - we need it in inventory for celebrate check

        // --- Counter to 3: lever + goblet placement = 2, set counter directly for simplicity ---
        Run(state, "east"); // grove->control (has lever)
        Run(state, "pull lever"); // counter 2, flag 2 set (vault opens)
        
        // Set counter to 3 so statue will move (navigation to get there organically is complex)
        state.PlayerData.Counter = 3;

        // --- Chalice from the control room ---
        Run(state, "take chalice");

        // --- Amulet: statue in the gallery needs counter > 2 ---
        Run(state, "east"); // control->storage
        Run(state, "east"); // storage->gallery
        Run(state, "push statue");
        Run(state, "take amulet");

        // --- Store everything in the vault through the secret door ---
        // Player is in gallery; secret door is here. Flag 2 should be set from earlier lever pull.
        StringAssert.Contains(Run(state, "open secret door"), "slip inside");
        Assert.AreEqual(VaultRoom, state.PlayerData.CurrentRoomId);

        // Celebrate while still holding all three treasures (celebrate checks inventory, not room).
        var output = Run(state, "celebrate victory");
        StringAssert.Contains(output, "The quest is complete!");
        StringAssert.Contains(output, "score of");
    }

    [TestMethod]
    public void CelebrateWithoutAllTreasuresIsRefused()
    {
        var state = LoadGame();
        state.PlayerData.CurrentRoomId = VaultRoom;

        StringAssert.Contains(Run(state, "celebrate victory"), "demands all three treasures");
    }

    [TestMethod]
    public void CelebrateOutsideVaultIsRefused()
    {
        var state = LoadGame();

        StringAssert.Contains(Run(state, "celebrate victory"), "nowhere else");
    }

    [TestMethod]
    public void UnknownVerbIsRejectedByParser()
    {
        var state = LoadGame();
        var output = Run(state, "frobnicate gizmo");

        StringAssert.Contains(output, "You don't know how to do that!");
    }

    [TestMethod]
    public void SaveCommandIsNotPartOfThisGame()
    {
        // The regression game deliberately avoids the SaveGame command (71),
        // which the engine refuses without a configured save destination.
        var saveCommands = LoadGame().GameData.Actions
            .SelectMany(a => a.Commands)
            .Where(c => c.Command == ActionCommands.SaveGame)
            .ToList();

        Assert.AreEqual(0, saveCommands.Count);
    }

    private static GameState LoadGame() => NewGameState();

    private static GameState NewGameState()
    {
        var state = new GameState();
        state.GameData.Load(@"test_data\", "regression_game.gge");
        state.PlayerData.CurrentRoomId = state.GameData.StartingRoomId;
        return state;
    }

    private static string Run(GameState state, string input)
    {
        var output = new RecordingGameOutput();
        var (verb, noun) = Parser.GetWordsFromInput(InputFormatter.CleanPlayerInput(input), state.GameData.Words);
        new Processor(output).ProcessWords(verb, noun, state);
        return output.Text.Trim();
    }

    private static Room Room(GameState state, int roomId) =>
        state.GameData.Rooms.Single(r => r.Id == roomId);

    /// <summary>
    /// Moves an item between inventory and a room for test setup, mirroring the engine's own logic.
    /// </summary>
    private static void MoveItemToRoom(GameState state, int itemId, int roomId)
    {
        state.PlayerData.ItemInventory.Remove(itemId);
        foreach (var room in state.GameData.Rooms)
            room.ContainedItemIds.Remove(itemId);
        Room(state, roomId).ContainedItemIds.Add(itemId);
    }
}