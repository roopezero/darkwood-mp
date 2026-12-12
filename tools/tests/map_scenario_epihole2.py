"""Map test steps for the epilogue's hole when both players wear the flat's formal clothes, done the other way round
from map_scenario_epihole.py: the host goes into the hole, and the client, still in its formal clothes, lands in the
crater with it, is undressed there and must be able to walk, crawl and die. The epilogue ends the game, so these run
alone (tools/run-test.sh map:epihole2)."""

POST = [
    # The host's last step starts the epilogue: the client goes in by itself, then on to the flat; the host follows.
    ("host", "epilogue-start", {"settle": 0}),
    ("client", "epilogue-in"),
    ("client", "epilogue-onward", "room", {"settle": 0}),
    ("host", "epilogue-at", "room"),
    # Both change into the formal clothes.
    ("host", "epiapt-wardrobe", {"settle": 0}),
    ("client", "epiapt-wardrobe", {"settle": 0}),
    # The host breaks both floorboards over the hole (16, then 17 beside it).
    ("host", "epiapt-bed-ready"),
    ("client", "epiapt-bed-ready"),
    ("host", "epiapt-floor-ready"),
    ("client", "epiapt-floor-ready"),
    ("host", "epiapt-floor"),
    ("client", "epiapt-floor-broken"),
    ("host", "epiapt-floor", "17"),
    ("client", "epiapt-floor-broken", "17"),
    ("client", "epibed-hole-open"),
    # The host goes into the hole: both games go on to the crater, the client, still in its formal
    # clothes, is undressed there as the hole does (that body has no walk, crawl or death clips); both must walk.
    ("host", "epibed-hole", {"settle": 0}),
    ("client", "epibed-clothes", "naked"),
    ("client", "epibed-free"),
    ("host", "epibed-free"),
    ("client", "epibed-clips"),
    ("host", "epibed-clips"),
    # The burned-forest ending, as in map:epihole: the host sets the Being on fire, both crawl to their death (the
    # client, once dressed, too), the pan runs in both games, and both reach the credits and a main menu that works.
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
