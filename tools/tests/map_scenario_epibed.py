"""Map test steps for the epilogue's hole and the bed's sleep ending, done by the client: the client breaks the
floorboard and goes into the hole, which takes its clothes, and the host's, still dressed in the crater, are taken too
(in both games, and as each sees the other's puppet); then, back in the room after the crater, the client lies down in
the bed, and the sleep's ending (the cutscene, the outcomes, the credits, a main menu that works) comes in both games.
Same format as map_scenario.py. The steps are in src/DarkwoodMP.MapTests/World/MapScenarioEpilogue.Bed.cs (and
.Flat.cs for the floorboard). The epilogue ends the game, so these run alone (tools/run-test.sh map:epibed);
map:epibed2 is the same with the host doing it."""

POST = [
    # The host's last step starts the epilogue: the client goes in by itself, then on to the flat; the host follows.
    ("host", "epilogue-start", {"settle": 0}),
    ("client", "epilogue-in"),
    ("client", "epilogue-onward", "room", {"settle": 0}),
    ("host", "epilogue-at", "room"),
    # The two floorboards over the hole (16 under the bed, then 17 beside it, which 16 uncovers; the hole opens
    # once both are broken): the client breaks them (as in map:epiapt).
    ("client", "epiapt-bed-ready"),
    ("host", "epiapt-bed-ready"),
    ("client", "epiapt-floor-ready"),
    ("host", "epiapt-floor-ready"),
    ("client", "epiapt-floor"),
    ("host", "epiapt-floor-broken"),
    ("client", "epiapt-floor", "17"),
    ("host", "epiapt-floor-broken", "17"),
    ("host", "epibed-hole-open"),
    # The client goes into the hole: both games go on to the crater; both are naked there (the host
    # is undressed as the hole does, or it couldn't walk, crawl or die), and each sees the other's puppet naked.
    ("client", "epibed-hole", {"settle": 0}),
    ("host", "epibed-clothes", "naked"),
    ("host", "epibed-puppet", "naked"),
    ("client", "epibed-puppet", "naked"),
    # Both can walk there.
    ("host", "epibed-free"),
    ("client", "epibed-free"),
    # Back to the room (the crater's other way out), where the client lies down in the bed: the sleep's cutscene
    # plays in both games, the host's outcomes come by themselves and end in the credits; the client gets to the
    # credits and a main menu that works.
    ("client", "epilogue-onward", "returnFromCrater", {"settle": 0}),
    ("host", "epilogue-at", "returnFromCrater"),
    ("client", "epibed-sleep", {"settle": 0}),
    ("host", "epibed-ending", {"settle": 0}),
    ("host", "epibed-outcomes", {"settle": 0, "timeout": 420}),
    ("client", "epilogue-menu-works", {"timeout": 220}),
]
