"""Map test steps for the epilogue's end reached by the client first. Same format as map_scenario.py. The steps are in
src/DarkwoodMP.MapTests/World/MapScenarioEpilogue*.cs. The epilogue ends the game, so these run alone
(tools/run-test.sh map:epicredits).

The client's outcomes screen ends first (EpilogueOutcomes.goToCredits): it tells the host (EpilogueStep 8) and
leaves; the host, with no outcomes screen of its own showing, goes to the credits too and back to the main menu."""

POST = [
    ("host", "epilogue-start", {"settle": 0}),
    ("client", "epilogue-in"),
    ("client", "epilogue-credits", {"settle": 0}),
    ("host", "epilogue-menu", {"timeout": 220}),
]
