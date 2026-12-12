using DarkwoodMP.Net;

namespace DarkwoodMP.World.Dreaming
{
    /// The bytes of MsgType.DreamEnd (both ways): str the outcome, str the
    /// shared dream that ended ("" for none), str the preset of the part
    /// that ended ("" if unknown).
    public static class DreamEnd
    {
        /// The payload, after Begin(MsgType.DreamEnd). A null outcome or
        /// dream is written as "".
        public static void Write(PacketWriter w, in DreamEnded end)
        {
            w.WriteStr(OrEmpty(end.Outcome));
            w.WriteStr(OrEmpty(end.Dream));
            w.WriteStr(OrEmpty(end.Part));
        }

        /// The outcome, the dream and the part.
        public static DreamEnded Read(PacketReader r)
        {
            string outcome = r.ReadStr();
            string dream = r.ReadStr();
            string part = r.ReadStr();
            return new DreamEnded
            {
                Outcome = outcome,
                Dream = dream,
                Part = part,
            };
        }

        static string OrEmpty(string s)
        {
            if (s == null)
            {
                return "";
            }

            return s;
        }
    }
}
