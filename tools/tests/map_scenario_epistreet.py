"""Map test steps for the epilogue's looping street (its first part, epilog_part1a_dream), walked by both players in
turn. Same format as map_scenario.py. The steps are in src/DarkwoodMP.MapTests/World/MapScenarioEpilogue.Street.cs.
The epilogue ends the game, so these run alone (tools/run-test.sh map:epistreet).

The street is two copies of one block of buildings, P1 and P2, each 3628 long (along z). Each block has two
30000-wide area triggers that fire each time a player walks in: in its lower half the other block is put right below
it, in its upper half right above (teleportObjects). Walking on, the player never reaches the end. With two players,
whoever walks into a trigger moves the blocks in every game (the host decides), and a block another player stands in
isn't moved: the walker has to wait for them. Both games are checked after every move, the host's moves and the
client's."""

# The blocks' z in the location (P1, P2) after each step.
START = ("0", "-3628")  # both players come in at z -511, in P1's lower half: P2 below P1
UP1 = ("0", "3628")  # P2 above P1
UP2 = ("7256", "3628")  # then P1 above P2
UP3 = ("7256", "10884")  # then P2 above P1 again
DOWN = ("7256", "3628")  # P2 back below P1


def blocks(where):
    return [("host", "epistreet-blocks", *where), ("client", "epistreet-blocks", *where)]


POST = [
    ("host", "epilogue-start", {"settle": 0}),
    ("client", "epilogue-in"),
    ("host", "epilogue-layout", {"settle": 0}),
    ("client", "epilogue-layout", "{host:1}", "{host:2}"),
    ("host", "epistreet-dump"),
    ("client", "epistreet-dump"),
    *blocks(START),
    # The host walks first, into P1's upper half: P2 goes above P1 in both games (nobody stood in P2).
    ("host", "epistreet-walk", "900", {"settle": 0}),
    *blocks(UP1),
    # The host walks on into P2's upper half, whose trigger would put P1 above P2: the client stands in P1, so P1
    # stays where it is in both games.
    ("host", "epistreet-walk", "4532", {"settle": 0}),
    *blocks(UP1),
    # The client follows into P2's upper half (its own trigger, a request to the host from 8000 along the trigger's
    # width): P1 is empty now and goes above P2 in both games.
    ("client", "epistreet-walk", "900", {"settle": 0}),
    ("client", "epistreet-walk", "4532", {"settle": 0}),
    *blocks(UP2),
    # The client walks first now, on into P1's upper half: P2 holds the host, so it stays.
    ("client", "epistreet-walk", "8160", {"settle": 0}),
    *blocks(UP2),
    # The host follows into P1's upper half: P2 is empty and goes above P1 in both games.
    ("host", "epistreet-walk", "8160", {"settle": 0}),
    *blocks(UP3),
    # The client turns back, into P1's lower half: P2 (empty) comes back below P1 in both games.
    ("client", "epistreet-walk", "6352", {"settle": 0}),
    *blocks(DOWN),
    ("host", "epistreet-dump", "end"),
    ("client", "epistreet-dump", "end"),
]
