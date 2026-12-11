"""Map test steps for the epilogue's hole and the bed's sleep ending, done by the host: the host breaks the floorboard
and goes into the hole, which takes its clothes; the client, still dressed in the crater, is undressed there too (in
both games, and as each sees the other's puppet); then, back in the room after the crater, the host lies down in the
bed, and the sleep's ending (the cutscene, the outcomes, the credits, a main menu that works) comes in both games.
Same format as map_scenario.py. The steps are in src/DarkwoodMP.MapTests/World/MapScenarioEpilogue.Bed.cs (and
.Flat.cs for the floorboard). The epilogue ends the game, so these run alone (tools/run-test.sh map:epibed2);
map:epibed is the same with the client doing it."""

POST = [
    # The host's last step starts the epilogue: the client goes in by itself, then on to the flat; the host follows.
    ("host", "epilogue-start", {"settle": 0}),
    ("client", "epilogue-in"),
    ("client", "epilogue-onward", "room", {"settle": 0}),
    ("host", "epilogue-at", "room"),
    # The two floorboards over the hole (16 under the bed, then 17 beside it, which 16 uncovers; the hole opens
    # once both are broken): the host breaks them (as in map:epiapt2).
    ("host", "epiapt-bed-ready"),
    ("client", "epiapt-bed-ready"),
    ("host", "epiapt-floor-ready"),
    ("client", "epiapt-floor-ready"),
    ("host", "epiapt-floor"),
    ("client", "epiapt-floor-broken"),
    ("host", "epiapt-floor", "17"),
    ("client", "epiapt-floor-broken", "17"),
    ("client", "epibed-hole-open"),
    # The host goes into the hole: both games go on to the crater; both are naked there (the client is
    # undressed as the hole does, or it couldn't walk, crawl or die), and each sees the other's puppet naked.
    ("host", "epibed-hole", {"settle": 0}),
    ("client", "epibed-clothes", "naked"),
    ("client", "epibed-puppet", "naked"),
    ("host", "epibed-puppet", "naked"),
    # Both can walk there.
    ("client", "epibed-free"),
    ("host", "epibed-free"),
    # Back to the room (the crater's other way out), where the host lies down in the bed: the sleep's cutscene plays
    # in both games, the host's outcomes come by themselves and end in the credits; the client gets to the credits
    # and a main menu that works.
    ("host", "epilogue-onward", "returnFromCrater", {"settle": 0}),
    ("client", "epilogue-at", "returnFromCrater"),
    ("host", "epibed-sleep", {"settle": 0}),
    ("client", "epibed-ending", {"settle": 0}),
    ("host", "epibed-outcomes", {"settle": 0, "timeout": 420}),
    ("client", "epilogue-menu-works", {"timeout": 220}),
]
