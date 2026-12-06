"""Map test steps for three things in the village cellar's dream (chapter 2) that map_scenario_basement.py doesn't
reach: the barricade, the moving tunnel and the chomper's kill; same format as map_scenario.py. The steps are in
src/DarkwoodMP.MapTests/World/MapScenarioBasement*.cs.

A thing's state is a word (cellar-state: the trigger object's own state, its triggers' fired flags, and where each
object its steps act on is and whether it's active); "{WHO:1}" puts WHO's last word into the other game's check
(cellar-state-is), so both games must have the same.

C1 (the client dives; the client acts first): the client hits the barricade, then the host does and breaks it; the
client walks
into the tunnel's repeating "move" trigger, then the host does; after each, the other game has the same state; then
the host turns back into the tunnel's "stop" trigger (it closes the tunnel's ends and ends the loop) and the client's
tunnel is closed and stopped the same. The
host's chomper wakes and kills the client: everyone's dream ends (the victim's death is its outcome), and both
players are back in the world, alive.

C2 (the host starts the dream; the host acts first): the same in the other order (the client turns back), and the
chomper kills the host.
"""

PRE_JOIN = []
IN_MAPS = False

CELLAR = "outside_village_ch2_cellar_01"
DIVE = "startDream_outside_village_ch2_cellar_01"
BARRICADE = "dream_village_cellar_barricade"
MOVE = "move"
STOP = "stop"


def acts(first, second):
    """Each of first and second hits the barricade and walks into the tunnel's move trigger; the other game's state
    must match after each."""
    steps = []
    for who, other in ((first, second), (second, first)):
        steps += [
            (who, "cellar-hit", BARRICADE, "1", "5"),
            (other, "cellar-state-is", BARRICADE, "{%s:1}" % who),
        ]
    # the second breaks it (280 health)
    steps += [
        (second, "cellar-hit", BARRICADE, "1", "400"),
        (first, "cellar-state-is", BARRICADE, "{%s:1}" % second),
    ]
    for who, other in ((first, second), (second, first)):
        steps += [
            (who, "cellar-move"),
            (other, "cellar-state-is", MOVE, "{%s:1}" % who),
            (other, "cellar-state", MOVE),
            (who, "cellar-state-is", MOVE, "{%s:1}" % other),
        ]
    # the second turns back: the stop closes the tunnel's ends and ends the loop in both games
    steps += [
        (second, "cellar-turn"),
        (first, "cellar-state-is", STOP, "{%s:1}" % second),
        (second, "cellar-state", MOVE),
        (first, "cellar-state-is", MOVE, "{%s:1}" % second),
    ]
    return steps


STEPS = [
    # C1
    ("client", "loc-go", CELLAR, {"settle": 3}),
    ("client", "basement-tank"),
    ("client", "chapter-fire", DIVE, {"settle": 0}),
    ("client", "basement-in"),
    ("host", "basement-in"),
    ("host", "cellar-scan"),
    ("client", "cellar-scan"),
] + acts("client", "host") + [
    ("host", "cellar-chomper-kill", "client"),
    ("client", "basement-out"),
    ("host", "basement-out"),
    ("client", "cellar-back"),
    ("host", "cellar-back"),
    ("client", "loc-back"),
    # C2
    ("host", "basement-start"),
    ("host", "basement-in"),
    ("client", "basement-in"),
] + acts("host", "client") + [
    ("host", "cellar-chomper-kill", "host"),
    ("host", "basement-out"),
    ("client", "basement-out"),
    ("host", "cellar-back"),
    ("client", "cellar-back"),
    ("host", "heal"),
    ("client", "heal"),
]
REQUIRE = []
