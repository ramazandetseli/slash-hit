using System;
using System.Globalization;
using System.Text;

namespace ShatterSurge
{
    public enum DuelState
    {
        Idle,
        Searching,
        InMatch,
        Finished
    }

    public struct RivalProfile
    {
        public string Name;
        public int AvatarIndex;
        public int Elo;
        public float SkillFactor;
    }

    public struct DuelSnapshot
    {
        public int Score;
        public float Distance;
        public int Balls;
        public bool IsAlive;
        public int SabotageCounter;
    }

    public struct MultiplayerPacket
    {
        public string PlayerName;
        public int AvatarIndex;
        public int Elo;
        public int Score;
        public float Distance;
        public int Balls;
        public bool IsAlive;
        public int SabotageCounter;

        public byte[] Serialize()
        {
            string safeName = string.IsNullOrEmpty(PlayerName) ? "Player" : PlayerName.Replace("|", "_");
            string payload = string.Format(
                CultureInfo.InvariantCulture,
                "SS1|{0}|{1}|{2}|{3}|{4:F2}|{5}|{6}|{7}",
                safeName,
                AvatarIndex,
                Elo,
                Score,
                Distance,
                Balls,
                IsAlive ? 1 : 0,
                SabotageCounter
            );
            return Encoding.UTF8.GetBytes(payload);
        }

        public static bool TryDeserialize(byte[] bytes, out MultiplayerPacket packet)
        {
            packet = default(MultiplayerPacket);
            if (bytes == null || bytes.Length == 0) return false;
            try
            {
                string raw = Encoding.UTF8.GetString(bytes);
                string[] parts = raw.Split('|');
                if (parts.Length < 9 || parts[0] != "SS1") return false;

                packet.PlayerName = parts[1];
                packet.AvatarIndex = int.Parse(parts[2], CultureInfo.InvariantCulture);
                packet.Elo = int.Parse(parts[3], CultureInfo.InvariantCulture);
                packet.Score = int.Parse(parts[4], CultureInfo.InvariantCulture);
                packet.Distance = float.Parse(parts[5], CultureInfo.InvariantCulture);
                packet.Balls = int.Parse(parts[6], CultureInfo.InvariantCulture);
                packet.IsAlive = parts[7] == "1";
                packet.SabotageCounter = int.Parse(parts[8], CultureInfo.InvariantCulture);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }

    public interface IMultiplayerTransport
    {
        bool IsConnected { get; }
        RivalProfile RemoteProfile { get; }
        void StartSession(int roomSeed, RivalProfile localProfile);
        void Step(float dt);
        void SendSnapshot(DuelSnapshot local, bool triggerSabotage);
        bool PollRemote(out DuelSnapshot remote, out bool receivedSabotage);
        void StopSession();
    }
}
