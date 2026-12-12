"""Map test steps for a joiner's Resync (the Direct section's "Reload the host's world") from inside the epilogue.
Same format as map_scenario.py. The steps are in src/DarkwoodMP.MapTests/World/MapScenarioEpilogue*.cs. The epilogue
ends the game, so these run alone (tools/run-test.sh map:epiresync).

Both players take the street's stairs to the corridor; the client then reloads the host's world. Its old world (still
in the epilogue) goes, the host's loads, and it goes back into the host's part, still in the session: not the end
screen. Then the client's outcomes screen ends first: the host follows it to the credits (map:epicredits too)."""

POST = [
    ("host", "epilogue-start", {"settle": 0}),
    ("client", "epilogue-in"),
    ("client", "epicellar-go", "corridor", {"settle": 0}),
    ("client", "epilogue-at", "corridor"),
    ("host", "epilogue-at", "corridor"),
    ("client", "epilogue-resync", "corridor", {"settle": 0}),
    ("host", "epilogue-at", "corridor"),
    ("client", "epilogue-at", "corridor"),
    # The client's outcomes are over first: its credits take the host there too.
    ("client", "epilogue-credits", {"settle": 0}),
    ("host", "epilogue-menu", {"timeout": 220}),
]
