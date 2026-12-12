"""Map test steps for the epilogue's later parts played together; same format as map_scenario.py. In the crater the
enemies are the host's in both games (the client's own are frozen, the host's shown by net id near the host's spot), a
death by either player reaches both, and the Being's two burnings (its shield's death, then its own, which starts the
fire) run in both games, whoever burns it (EPICRATER_BY=client: the client does; default the host). Then both crawl to
their death and the pan and outcomes follow, as in map_scenario_epilogue.py. The steps are in
src/DarkwoodMP.MapTests/World/MapScenarioEpilogue*.cs (tools/run-test.sh map:epicrater)."""

import os

BY = os.environ.get("EPICRATER_BY", "host")
OTHER = "client" if BY == "host" else "host"

POST = [
    ("host", "epilogue-flag", "talkingTree_burnt", {"settle": 3}),
    ("host", "epilogue-start", {"settle": 0}),
    ("client", "epilogue-in"),
    ("client", "epilogue-next", {"settle": 0}),
    ("host", "epilogue-moved", "epilog_part1a_dream"),
    ("client", "epilogue-onward", "crater", {"settle": 0}),
    ("host", "epilogue-at", "crater"),
    ("host", "epicrater-dump"),
    ("client", "epicrater-dump"),
    # The crater's enemies: the host's, shown in the client's game; the client's own don't run.
    ("host", "epicrater-enemies", {"settle": 0}),
    ("client", "epicrater-enemies", "{host:1}", {"settle": 0}),
    # One killed by BY is dead in the other game too.
    (BY, "epicrater-kill", {"settle": 0}),
    (OTHER, "epicrater-dead", "{%s:1}" % BY, {"settle": 0}),
    # The Being burned by BY: its shield, then itself; both burnings and the fire reach the other game.
    (BY, "epicrater-being", "1", {"settle": 0}),
    (OTHER, "epicrater-being-burned", "1", {"settle": 0}),
    (BY, "epicrater-being", "2", {"settle": 0}),
    (OTHER, "epicrater-being-burned", "2", {"settle": 0}),
    ("host", "epicrater-fire", {"settle": 0}),
    ("client", "epicrater-fire", {"settle": 0}),
    ("host", "epicrater-dump", "burned"),
    ("client", "epicrater-dump", "burned"),
    # The sleepers the Being's death woke are the host's too.
    ("host", "epicrater-enemies", "being", {"settle": 0}),
    ("client", "epicrater-enemies", "{host:1}", {"settle": 0}),
    # The crawl to death, the pan and the outcomes, as in map_scenario_epilogue.py.
    # The client's burning forest can't kill them while the host's crawl alone is checked.
    ("client", "epilogue-unhurt", "on"),
    ("host", "epilogue-crawl-die", {"settle": 0}),
    ("host", "epilogue-held", {"settle": 0}),
    ("client", "epilogue-unhurt", "off"),
    ("client", "epilogue-crawl-die", {"settle": 0}),
    ("host", "epilogue-pan", {"settle": 0}),
    ("client", "epilogue-pan", {"settle": 0}),
    ("host", "epilogue-outcomes", {"settle": 0, "timeout": 320}),
    ("client", "epilogue-menu-works", {"timeout": 220}),
]
