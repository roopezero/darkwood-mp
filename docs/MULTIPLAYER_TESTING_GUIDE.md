# Multiplayer testing guide

How to run DarkwoodMP's in-game tests in parts: groups, map batteries, their isolation and cleanup, and what the
time goes on. `.claude/skills/darkwood-test/SKILL.md` describes each test; `tools/run-test.sh --help` the options.

## Commands

```
tools/run-test.sh --list                          # every test, group and map battery
tools/run-test.sh --plan ITEM...                  # what would run, in order, prerequisites added; runs nothing
tools/run-test.sh ITEM...                         # tests, groups and batteries, mixed, in any order
tools/run-test.sh map:enemies map:world host-world
tools/run-test.sh all map:far                     # all can be mixed with other items
```

| Item | What runs |
|---|---|
| a test name | that test (`handshake`, `host-world`, `client-drop`, ...) |
| `all` | the 28 scripted-peer tests (not `shots`, `options`, `map`, `map4`) |
| `full` | `all`, then `map` |
| `net` | handshake host-menu host-upnp host-reload client-reload client-away client-menu client-drop steam |
| `combat` | host-combat host-elsewhere client-enemies |
| `world` | capture host-world client-world host-death |
| `chars` | host-chars client-chars host-progress |
| `story` | host-chapter client-chapter host-end client-end client-epilogue |
| `menus` | menu-entry shots options drag tooltips |
| `authority` | host-authority client-authority |
| `map` | the full two-game scenario: every module in one world (`tools/tests/map_scenario.py`) |
| `map:NAME` | `tools/tests/map_scenario_NAME.py` alone, from a fresh test world and a fresh client join |
| `maps` | every map battery, one after another, except modules with `IN_MAPS = False` |
| `map4` | the host and three client games (`MAP_CLIENTS=4` for four), `tools/tests/map4_scenario.py`; `MAP_SCENARIO=map4_push` plays the pushing scenario instead (players' bodies pushing furniture, lamps and door leaves, re-bumps by other players, a hit's push, a client whose copy is switched off, a far house, players standing in each other) |

The batteries are data: every `tools/tests/map_scenario_NAME.py` is `map:NAME`, so a new module is a battery as soon
as it exists. Now: core, corpse (story NPCs' corpses: killed by either player, shown and looted once in both games; and a corpse removed while a player has it open leaves no window), dreams, enemies, far, farevents, fixchecks, gaps, hostile, issues, items1, items2, lights (the lights on the other players' puppets, and each game's view drawn from its own player), locations,
night, npcs, repair (a door and furniture repaired by the client stay repaired), shortcut and shortcut2 (the village shortcut; shortcut2 with the client in the village first; each trip's view checked and screenshotted), skills, status, sweep, view (the Dry Meadow markings: each game dark only while its own player is in them, and every game's view light watched each frame while walking up at running speed), world, and dogfull (the whole scenario with the dog watch; not in `maps`). `MAP_SCENARIO=map4_view tools/run-test.sh map4` runs the view checks with four games (the markings with players 0, 1500 and 6000 behind, each player's torch, flashlight and lantern seen by every other game, four lanterns at the Old Woods hideout).
`map:epilogue_start` doesn't either: its module says `HOST_WORLD = "new"` and `HOST_ARGS = "--dwmp-start-epilogue burned"`
(added to the host's launch arguments), so the host starts a new game with *Start at: Epilogue* and the Tree burned,
which goes into the epilogue by itself (its `PRE_JOIN` steps check that before the client starts); the client then
joins it there (the Tree's flag reaches it), and the epilogue goes through as in `map:epilogue`. `map:epilogue_late`
is the same with the host playing on alone to the flat before the client joins, which must land in the flat.
`map:epicrater` goes to the crater as `map:epilogue` does and checks that its enemies are the host's in both games
(the client's own frozen, the host's shown by net id), that one killed by either player dies in both, and that the
Being's two burnings and the fire they start run in both games; `EPICRATER_BY=client` has the client do the killing
and burning instead of the host.
`map:epibed` goes to the flat, where the client breaks both floorboards over the hole and goes in: in the crater
both are naked (the host's clothes are taken there, as the hole does), in both games and on both puppets, and both
can walk; back in the room after the crater the
client lies down in the bed, the sleep's cutscene plays in both games, and the host's outcomes (never turned on by
the test) end in the credits, with the client following to a working main menu. `map:epibed2` is the same with the
host doing it. `map:epihole` has both players change into the flat's formal clothes first; the client goes into the
hole, and the host, still dressed, must be undressed in the crater, walk, crawl and die (the real CrawlStart clip
playing), and both reach the credits and a working main menu; `map:epihole2` is the same with the host going in.
`map:epistuck` has the client never die in the burning forest: the pan comes for both after the minute's wait, and
the client still reaches the credits and a working main menu.

`map:epistreet` walks the first part's looping street: each player in turn walks into the triggers that move its two
blocks of buildings, and both games' blocks are checked after every walk (a move is shared whoever walks, and a block
another player stands on isn't moved).
`map:prologue` doesn't play the test world either: its module says `HOST_WORLD = "new"`, so the host
starts a new game on a fresh copy of your saves (the prologue not skipped, hosting once the intro film is over) and
the client joins it in the forest; `FINAL_AROUND_HOST = True` takes the final dumps around the host at the hideout.
In the forest each player in turn takes the house door's key from the wardrobe and the other unlocks and opens the
door with it (the key is a dream entry, shared because the forest is dreamt together); the key must be in both
journals until the prologue ends and in neither after it. About 6.5 minutes.
The `showcase_*` batteries (`IN_MAPS = False`) record the docs' clips rather than test anything new; see "Clips for
the docs" in `docs/DEVELOPMENT.md`.
`map_scenario_core.py` holds the scenario's first steps (door, take and drop, clock), which used to live only in
`map_scenario.py`; the full scenario is unchanged (same PRE_JOIN, STEPS, POST and REQUIRE, checked by hash).

Each item runs once, in the order given. A client test whose input isn't in `$WORK` gets it made first: `capture`
(world.pkl) before the first client test, `host-world` (world_rec.pkl) before `client-world`.

From a shell outside the desktop session (an agent's), the runner uses `DISPLAY=:0` and the newest
`/run/user/UID/xauth_*` when no display is set and `xdpyinfo` answers; otherwise it fails at once. Without a display
the game stops at "Loading in SingleInstance mode" (Player.log: "Desktop is 0 x 0 @ 0 Hz"); the runner prints the end
of Player.log when the game doesn't reach its main menu.

## Results

Each item's output goes to `$WORK/logs/ITEM.out` (`map:far` is `map-far.out`); map dumps and the client's log to
`$WORK/map` (full) or `$WORK/map-NAME`. The run ends with a table: item, result, seconds, the first failure line, and
for each failed item its log and the command that reruns it alone (`WORK=... tools/run-test.sh ITEM`).

- **PASS**: the test has a verdict of its own and nothing failed: map, map:*, map4, options, tooltips, menu-entry, capture
  (world.pkl written), host-world (world_rec.pkl written).
- **RAN**: nothing failed (no FAIL line, no time-out, no exception), but the test prints what it saw and a person
  reads it. Most scripted-peer tests are this today (see the follow-ups).
- **FAIL**: a FAIL line, `FAILED STEP` (mapdriver), differing dumps, a time-out, an exception in Player.log, a
  Python traceback, or the test's body stopping (`die` ends that test only, not the run).

`combattest.py` now exits 1 with `FAIL never happened: ...` when an event it was told to wait for (its UNTIL list)
never came, so host-combat, host-reload and host-end fail on a missing event instead of only printing it.

## Isolation and cleanup

- One host game runs the whole list (`--dwmp-test-control 27799`); before each item it is sent `reset` (leave the
  session and world, back to the main menu) and the item's arguments.
- A map item starts the host on `--dwmp-testworld --dwmp-reset`: `TestWorld.Start` deletes
  `BepInEx/cache/DarkwoodMP/testworld` and copies your saves there again, then builds the test stations. So every
  map battery plays a fresh world, whatever ran before.
- The client game (map items) is kept running between map items and sent `reset`, then `args --dwmp-join ...`,
  with its downloaded worlds deleted first (`MAP_FRESH_CLIENT=1` starts it again for each item instead). It is
  stopped after a map item when the next item isn't one.
- A module run alone runs its `AT_JOIN` steps before its `STEPS` (map_scenario_issues.py's join check used to be
  skipped when it ran alone), a module with only `POST` steps (dreams) runs, and every module alone ends with the
  `alive` checks the full scenario ends with.
- After each item: the host game sent back to its main menu (FAIL if it doesn't go), client game 1 stopped (unless a
  map item is next), downloaded worlds left in the host's and client's `BepInEx/cache/DarkwoodMP/worlds` listed and
  removed, and your saves compared with their hashes from the start (the run stops if they changed).
- `game_stop` now stops only the host game (by its folder), not the client games.

## Where the time goes

Measured on 2026-11-12 (one machine, the runner's "took N s" and mapdriver's `phase:` lines).

`all` (25 items): **1213 s (20 min)**, no FAIL; steam SKIP (no Steam client running). Per test, seconds:
host-world 121, client-world 82, client-authority 81, host-authority 70, host-combat 68, steam 64 (the mod waits
60 s for Steam before it says "no Steam"), client-epilogue 63, host-chapter 62, client-end 52, host-chars 51,
host-reload 50, client-chars 46, host-death 44, handshake 43, host-elsewhere 38, client-enemies 36, host-menu 33,
host-end 31, host-progress 30, client-away 27, client-drop 27, menu-entry 26, client-chapter 22, capture 19,
client-reload 18. `net` alone: 295 s (8 items, capture added). Most of a host test is the game loading a fresh
sandbox copy (about 15 s) and the hooks' own timers (`--dwmp-test-reload 15`, `--dwmp-test-menu 10`).

`maps` (22 batteries, one host game, the client game kept between them): **4859 s (81 min)**. A map item's
fixed cost is about 45 s: the host's test world loaded and built 14-21 s, pre-join steps 0-12 s, client join
17-19 s, the final dumps 1-2 s, then the reset, cleanup and save check. The join is the same with a kept client
game (17 s) as with one started for it (19 s, counted from its control port answering): it is the world download
and load, so keeping the client game saves only its start-up. Per battery, total s (steps / their s):
enemies 664 (211 / 624), savage 561 (112 / 517), ui 505, items2 484 (165 / 441), world 451, gaps 247 (68 / 202),
issues 171 (29 / 118), fixchecks 165 (38 / 125), far 148 (25 / 103), locations 148 (31 / 107), npcs 134 (34 / 90),
farevents 132 (34 / 92), hostile 131 (32 / 84), night 103 (17 / 57), items1 101 (24 / 56), status 93 (5 / 18),
skills 92 (10 / 30), dreams 88 (POST only), core 75 (9 / 29), dice 48 (5 / 8), join 48 (3 / 5). ui and world ran
into a 180 s step time-out (see below), so theirs are not their real lengths. In the order checks: map:far
148-151 s (4 runs), map:sweep 105-109 s (the 3 runs that passed).

Mapdriver now also waits, before the join, until the host's dropped items have stopped moving (a phase line says
how long: 7-12 s, which adds that to each map item); the settle after each step is unchanged. `MAP_SETTLE=SECS` sets a shorter default settle for quick
runs (steps with their own settle keep it); the modules' SETTLE is the reference, and a pass with a shorter one
is not a pass with the default.

## Not done yet

- `maps` in one run doesn't pass yet (2026-11-12: 7 of 22 passed). The causes found:
  - The test kit's overflow (chainTrap, bandages, wire, rope) is dropped while the test world is built and still
    rolls when a kept client game joins; each game lets it roll on, and the dumps differed by 2-16 (dice, dreams,
    enemies, farevents, fixchecks, locations, skills; map:sweep once in four, after map:far). Mapdriver now waits for them to rest
    (7-12 s): dice, dreams, skills and fixchecks then passed in one run, the client game kept (440 s for the 4).
  - Mod bug: the host keeps its players' characters in memory by the save folder's path
    (`Characters.Records()`), so a new world in the same folder (each `--dwmp-reset` test world) gets the last
    one's records. After map:status's permadeath, the next batteries' client was "dead for good" on joining
    (sweep: "our player is dead"); its walks then never ended (ui, world: 180 s step time-outs).
  - Not yet looked at: issues (`wb-use`: no free slot in our bags), items2 (`i2-hurt gun`: no damage),
    night (journal differs), npcs (`npc-died`), status (`join-waited`: world not ready).
- Real verdicts for the RAN tests: worldobs.py (host-world, host-death, host-elsewhere) and storytest.py
  (host-chapter) need their expected events listed and checked, as combattest.py now does.

## Lag

Every test runs on localhost, where messages arrive at once. `DWMP_LAG_MS=N` in the environment of `tools/run-test.sh`
(the games inherit it) holds every message a game gets for N ms before handling it, in order (`Net/Session.cs`), as an
internet link does: `DWMP_LAG_MS=120 MAP_SCENARIO=map4_push tools/run-test.sh map4`. Without it, a client's own push
coming back from the host a moment later (P01 in `reports/0.27.0/TRIAGE.md`) never showed.
