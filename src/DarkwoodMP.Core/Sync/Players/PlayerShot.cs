using DarkwoodMP.Net;

namespace DarkwoodMP.Sync.Players
{
    /// The bytes of MsgType.PlayerShot (either way): u64 player, str muzzle
    /// prefab, str muzzle particles, u8 flash, vec3 muzzle offset, str the
    /// gun's item type if it fires projectiles ("" if not), u8 projectiles
    /// a shot, f32 spread (degrees either side).
    public static class PlayerShot
    {
        /// The payload, after Begin(MsgType.PlayerShot).
        public static void Write(
            PacketWriter w, ulong owner, in MuzzleFlash shot)
        {
            w.W.Write(owner);
            w.WriteStr(shot.Muzzle);
            w.WriteStr(shot.Particles);
            w.W.Write(shot.Flash);
            w.Write(shot.Offset);
            w.WriteStr(OrEmpty(shot.Item));
            w.W.Write(shot.Projectiles);
            w.W.Write(shot.Spread);
        }

        static string OrEmpty(string s)
        {
            if (s == null)
            {
                return "";
            }

            return s;
        }

        /// The player it says, and what the shot shows.
        public static (ulong owner, MuzzleFlash shot) Read(PacketReader r)
        {
            ulong owner = r.R.ReadUInt64();
            string muzzle = r.ReadStr();
            string particles = r.ReadStr();
            byte flash = r.R.ReadByte();
            Vec3 offset = r.ReadVec3();
            string item = r.ReadStr();
            byte projectiles = r.R.ReadByte();
            float spread = r.R.ReadSingle();
            var shot = new MuzzleFlash
            {
                Muzzle = muzzle,
                Particles = particles,
                Flash = flash,
                Offset = offset,
                Item = item,
                Projectiles = projectiles,
                Spread = spread,
            };

            return (owner, shot);
        }
    }
}
