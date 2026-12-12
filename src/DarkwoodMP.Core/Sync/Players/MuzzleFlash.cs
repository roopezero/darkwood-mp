namespace DarkwoodMP.Sync.Players
{
    /// What a PlayerShot shows at the gun's muzzle, and the projectiles a
    /// gun like the flamethrower sends out.
    public readonly struct MuzzleFlash
    {
        /// The muzzle prefab in the FX pool; "" for none.
        public string Muzzle { get; init; }

        /// The muzzle particles in the FX pool; "" for none.
        public string Particles { get; init; }

        /// Not 0: FX/Muzzle/PistolFlash too. Relayed as it came.
        public byte Flash { get; init; }

        /// Where the muzzle is from the player (x right, y up).
        public Vec3 Offset { get; init; }

        /// The gun's item type when it fires projectiles (InvItem.item, a
        /// flamethrower's flames); "" for a gun that doesn't.
        public string Item { get; init; }

        /// How many projectiles one shot sends (InvItem.projectileAmount).
        public byte Projectiles { get; init; }

        /// Degrees either side of the aim each one may go (the player's
        /// currentAim as it fired).
        public float Spread { get; init; }
    }
}
