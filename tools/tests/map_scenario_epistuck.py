"""Map test steps for the burned-forest ending when the client never dies (players reported a player in the flat's
formal clothes who couldn't crawl or die): the host sets the Being on fire and crawls to its death, the client stays
alive, and after the pan's wait (a minute) the pan runs in both games anyway; the host's outcomes end in the credits,
and the client must still reach the credits and a main menu that works. The steps are in
src/DarkwoodMP.MapTests/World/MapScenarioEpilogue*.cs. The epilogue ends the game, so these run alone
(tools/run-test.sh map:epistuck)."""

POST = [
    ("host", "epilogue-start", {"settle": 0}),
    ("client", "epilogue-in"),
    ("client", "epilogue-onward", "crater", {"settle": 0}),
    ("host", "epilogue-at", "crater"),
    ("host", "epilogue-burn", {"settle": 0}),
    ("client", "epilogue-burned"),
    ("host", "epilogue-crawl-die", {"settle": 0}),
    # The client doesn't die: the pan comes by the minute's wait.
    ("host", "epilogue-pan", {"settle": 0, "timeout": 150}),
    ("client", "epilogue-pan", {"settle": 0, "timeout": 150}),
    ("host", "epilogue-outcomes", {"settle": 0, "timeout": 320}),
    ("client", "epilogue-menu-works", {"timeout": 220}),
]
