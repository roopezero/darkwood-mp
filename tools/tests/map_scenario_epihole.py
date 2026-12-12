"""Map test steps for the epilogue's hole when both players wear the flat's formal clothes: both change at the wardrobe,
the client breaks the floorboards and goes into the hole, and the host, who stayed in the room in its formal clothes,
lands in the crater with them, is undressed there and must be able to walk (players reported being stuck). Same format
as map_scenario.py. The steps are in src/DarkwoodMP.MapTests/World/MapScenarioEpilogue*.cs. The epilogue ends the
game, so these run alone (tools/run-test.sh map:epihole)."""

POST = [
    # The host's last step starts the epilogue: the client goes in by itself, then on to the flat; the host follows.
    ("host", "epilogue-start", {"settle": 0}),
    ("client", "epilogue-in"),
    ("client", "epilogue-onward", "room", {"settle": 0}),
    ("host", "epilogue-at", "room"),
    # Both change into the formal clothes.
    ("client", "epiapt-wardrobe", {"settle": 0}),
    ("host", "epiapt-wardrobe", {"settle": 0}),
    # The client breaks both floorboards over the hole (16, then 17 beside it).
    ("client", "epiapt-bed-ready"),
    ("host", "epiapt-bed-ready"),
    ("client", "epiapt-floor-ready"),
    ("host", "epiapt-floor-ready"),
    ("client", "epiapt-floor"),
    ("host", "epiapt-floor-broken"),
    ("client", "epiapt-floor", "17"),
    ("host", "epiapt-floor-broken", "17"),
    ("host", "epibed-hole-open"),
    # The client goes into the hole: both games go on to the crater, the host, still in its formal clothes,
    # is undressed there as the hole does (that body has no walk, crawl or death clips); both must be able to walk.
    ("client", "epibed-hole", {"settle": 0}),
    ("host", "epibed-clothes", "naked"),
    ("host", "epibed-free"),
    ("client", "epibed-free"),
    ("host", "epibed-clips"),
    ("client", "epibed-clips"),
    # The burned-forest ending: the host sets the Being on fire, both crawl to their death (the host, once dressed,
    # too), the pan runs in both games, and both reach the credits and a main menu that works.
    ("host", "epilogue-burn", {"settle": 0}),
    ("client", "epilogue-burned"),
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
