# Regression Quest Walkthrough

A guide to playing the GGE regression game manually. This game exercises every engine feature except saving.

## Starting the Game

From the repository root, run the Console UI with the regression game database:

```bash
dotnet run --project ConsoleUI -- GameEngine_Tests/test_data/regression_game.gge
```

Or if you've built the engine:

```bash
glavo-game-engine.exe GameEngine_Tests/test_data/regression_game.gge
```

You'll see the opening narration and find yourself at the **Mossy gate** (Room 0).

## The Map

```bash
Gate(0) ←west→ Grove(1) ←west→ Control(2) ←west→ Storage(4) ←west→ Gallery(6)
                                      ↓ east
                                  RoundChamber(5)
                                  
Special locations (teleport-only):
  DarkCave(3), Vault(7), Shrine(8)
```

**Walkable path:** Gate → Grove → Control → Storage → Gallery  
**One-way exit:** Storage → Round Chamber (no return west)  
**Teleport destinations:** Dark Cave, Treasure Vault, Quiet Shrine

## Items

| Item | Location | Notes |
| ------ | ---------- | ------- |
| notice board | Gate | Read for hints |
| brass key | Hidden under rug in Storage | Search once to reveal |
| stone pedestal | Grove | Place treasures here |
| golden goblet | Grove pedestal | **Treasure #1** |
| iron lever | Control room | Pull three times |
| silver chalice | Control room shelf | **Treasure #2** |
| oil lamp | Dark cave | Keeps darkness away |
| dusty rug | Storage | Search to find key |
| crystal amulet | Revealed by statue | **Treasure #3** |
| stone altar | Round chamber | Decorative |
| secret door | Gallery | Opens with key + vault open |
| marble statue | Gallery | Push when counter ≥ 3 |
| old well | Storage | Swaps bucket and lantern |
| iron lantern | Grove (after well swap) | Alternative light source |
| bronze gong | Control room | Strike for flavor |
| teleporter pad | Round chamber | Needs amulet to activate |
| quiet shrine | Shrine room | Returns amulet after teleport |
| vault door | Treasure vault | Open before using secret door |

## Step-by-Step Victory Route

### 1. Opening (Gate)

```bash
> wait
```

The opening narration chains through continue actions. You'll learn the goal: collect three treasures and store them in the vault.

### 2. Explore East

```bash
> east          (to Grove)
> look          (see pedestal, goblet, lantern)
> take goblet   (Treasure #1)
> east          (to Control room)
```

### 3. The Lever Puzzle (Control Room)

```bash
> pull lever    (first pull — counter increments)
> pull lever    (second pull — counter increments)
> pull lever    (third pull — counter reaches 3, unlocks statue)
```

The lever must be pulled **three times** to raise the counter high enough for the statue puzzle later.

### 4. Continue East

```bash
> east          (to Storage room)
```

### 5. Find the Key (Storage)

```bash
> search rug    (reveals brass key hidden underneath)
> take key      (now carry the key)
```

The rug can only be searched once. After that, it stays searched.

### 6. The Well Swap (Optional Flavor)

Still in Storage:

```bash
> swap bucket   (swaps bucket and lantern locations between Storage and Grove)
```

This demonstrates item movement commands. The lantern moves to the grove, the bucket to storage.

### 7. Return West for Chalice

```bash
> west          (back to Control room)
> take chalice  (Treasure #2)
> east          (back to Storage)
> east          (to Gallery)
```

### 8. The Statue Puzzle (Gallery)

With counter ≥ 3 from the lever:

```bash
> push statue   (reveals hidden alcove with crystal amulet)
> take amulet   (Treasure #3)
```

If the counter is below 3, the statue won't move. Go back and pull the lever more times.

### 9. The Secret Door (Gallery)

To reach the treasure vault, you need both the key AND an open vault door:

```bash
> open secret door
```

If you get "The door will not open...", check:

- Do you have the brass key?
- Is the vault door already open? (Visit the vault first via teleporter if needed)

### 10. Darkness and the Lamp (Optional Challenge)

There's a trapdoor in the Control room:

```bash
> trap trapdoor   (drops you into Dark cave)
> feel            (triggers darkness check — without lamp, you fall into pit and die)
```

To survive:

1. First visit: fall into the dark cave without a lamp → game over (demonstrates death mechanic)
2. Reload and go back to Control room
3. Take the lamp from Dark cave (if you survived) or avoid the trapdoor
4. With lamp in inventory, `feel` clears the darkness flag

**Refill depot:** If your lamp runs out of fuel, return to Control room and:

```bash
> refill depot
```

### 11. The Teleporter (Round Chamber)

From Storage, go east to Round chamber:

```bash
> east          (to Round chamber — one-way trip!)
> use pad       (requires amulet in inventory)
```

This teleports you to the **Quiet shrine**. The amulet is consumed (moved to the pad's location).

To get the amulet back:

```bash
> pray pad      (shrine returns amulet to its place beside the teleporter)
```

Then travel back west to Storage, then east to Gallery to retrieve it.

### 12. The Echo Chamber (Flavor)

In the Round chamber:

```bash
> echo hello    (the echo chamber repeats what you say)
```

This only works in the Round chamber. Elsewhere, it's silent.

### 13. Strike the Gong (Flavor)

Back in Control room:

```bash
> strike gong   (sounds where it hangs)
```

### 14. Mirror Self (Flavor)

Anywhere:

```bash
> mirror self   (shows reflection and displays counter value)
```

Only works if there's a mirror-like item present.

### 15. Victory! (Treasure Vault)

Once you have all three treasures (goblet, chalice, amulet) in your inventory:

```bash
> celebrate victory
```

This ends the game with a score display. The celebration requires:

- All three treasures in **inventory** (not just in the room)
- Being in the Treasure vault (Room 7)

If you're missing a treasure or in the wrong room, the action is refused.

## Alternative: Using the Secret Door

Instead of the teleporter route, you can reach the vault through the gallery:

1. Get the key (search rug in Storage)
2. Open the vault door first (visit vault via some other means, or the door starts closed)
3. In Gallery: `open secret door` → moves you to Vault

## Useful Commands

| Command | Aliases | Effect |
| --------- | --------- | -------- |
| look | l, examine, read | Describe current room |
| inventory | i, inv | List carried items |
| take [item] | get [item] | Pick up item |
| drop [item] | leave [item] | Drop item |
| take all | get everything | Pick up all takeable items |
| drop all | leave everything | Drop entire inventory |
| score | — | Show progress (doesn't win) |
| help | h | Show help text |
| quit | q | Exit game |
| n/s/e/w/u/d | north/south/east/west/up/down | Move directions |

## Troubleshooting

**"I don't see that here"** — Check you're in the right room. Use `look` to see what's present.

**"The statue is unmoved"** — Your counter is below 3. Go back to Control room and pull the lever more times.

**"The door will not budge"** — You need the brass key. Search the rug in Storage.

**"The teleporter hums"** — You need the crystal amulet in your inventory.

**Darkness/pit death** — Without the lamp, entering the dark cave and using `feel` triggers the pit death. This is intentional to demonstrate the die command.

## Testing Notes

- Every action fires correctly with proper conditions
- All 20 condition types work (flag checks, counter thresholds, item presence, etc.)
- Darkness/lamp mechanics interact properly
- Victory route completes end-to-end
- Error cases are handled gracefully

See [readme.md](readme.md) for testing infrastructure details.
