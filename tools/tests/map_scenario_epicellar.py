"""Map test steps for the epilogue street's building and its cellar (the first part, epilog_part1a_dream). Same
format as map_scenario.py. The steps are in src/DarkwoodMP.MapTests/World/MapScenarioEpilogue.Cellar*.cs. The
epilogue ends the game, so these run alone (tools/run-test.sh map:epicellar).

The building's stairs swap its whole ground floor (PIETRO) for its cellar (PIWNICA), which stand in one spot, with
the cellar's darkness around it. That is the walker's own: a player out on the street or in the ground floor keeps
the ground floor and sees no darkness. Furniture dragged in the ground floor while the other player is down in the
cellar (the floor hidden in that game) ends where it was dragged there too. Both orders."""

POST = [
    ("host", "epilogue-start", {"settle": 0}),
    ("client", "epilogue-in"),
    ("host", "epicellar-floor", "pietro"),
    ("client", "epicellar-floor", "pietro"),
    # The client goes down: its game shows the cellar, the host's (out on the street) keeps the ground floor.
    ("client", "epicellar-go", "down", {"settle": 0}),
    ("client", "epicellar-floor", "piwnica"),
    ("host", "epicellar-floor", "pietro"),
    # The host drags the ground floor's furniture: the client's copy (hidden there) ends there too.
    ("host", "epicellar-drag", "pietro", {"settle": 0}),
    ("client", "epicellar-item", "pietro", "{host:1}", "{host:2}", "{host:3}"),
    # The client comes back up and sees it there.
    ("client", "epicellar-go", "up", {"settle": 0}),
    ("client", "epicellar-floor", "pietro"),
    ("client", "epicellar-item", "pietro", "{host:1}", "{host:2}", "{host:3}"),
    ("host", "epicellar-floor", "pietro"),
    # Now the host goes down: the client (in the ground floor) keeps it, and drags its furniture.
    ("host", "epicellar-go", "down", {"settle": 0}),
    ("host", "epicellar-floor", "piwnica"),
    ("client", "epicellar-floor", "pietro"),
    ("client", "epicellar-drag", "pietro", {"settle": 0}),
    ("host", "epicellar-item", "pietro", "{client:1}", "{client:2}", "{client:3}"),
    ("host", "epicellar-go", "up", {"settle": 0}),
    ("host", "epicellar-floor", "pietro"),
    ("host", "epicellar-item", "pietro", "{client:1}", "{client:2}", "{client:3}"),
    ("client", "epicellar-floor", "pietro"),
]
