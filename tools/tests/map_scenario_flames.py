"""Map test steps for a flamethrower fired by one player and seen in the other's game; same format as map_scenario.py.
The steps are in src/DarkwoodMP.MapTests/World/MapScenarioFlames.cs.

The shooter's own game makes the flames (Player.spawnBullet: Flame projectiles), which burn what they touch; its
PlayerShot names the gun, so the other game shows the same flames flying from the shooter's puppet, harmless. Both
orders: the host fires, then the client."""

PRE_JOIN = []
IN_MAPS = False

STEPS = [
    ("client", "fl-mark"),
    ("host", "fl-fire", "10", {"settle": 0}),
    ("client", "fl-seen", "8"),
    ("host", "fl-mark"),
    ("client", "fl-fire", "10", {"settle": 0}),
    ("host", "fl-seen", "8"),
]
