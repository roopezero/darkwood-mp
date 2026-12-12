"""Map test steps for the epilogue street's real stairs up to the corridor (the next part), taken by the client. Same
format as map_scenario.py. The steps are in src/DarkwoodMP.MapTests/World/MapScenarioEpilogue*.cs. The epilogue ends
the game, so these run alone (tools/run-test.sh map:epistairs; map:epistairs2 has the host take them).

The parts move on together: the client's walk into event_epilog_transportToCorridor (an endDream step with the next
part's name as its outcome) takes both games to the corridor, and they stay there: no game is pushed on into the flat."""

POST = [
    ("host", "epilogue-start", {"settle": 0}),
    ("client", "epilogue-in"),
    ("host", "epicellar-dump"),
    ("client", "epicellar-go", "corridor", {"settle": 0}),
    ("client", "epilogue-at", "corridor"),
    ("host", "epilogue-at", "corridor", {"settle": 10}),
    # A while later, both still there.
    ("host", "epilogue-at", "corridor"),
    ("client", "epilogue-at", "corridor"),
]
