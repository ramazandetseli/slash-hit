using System;
using System.Net;
using System.Net.Sockets;

namespace ShatterSurge
{
    public class LanUdpTransport : IMultiplayerTransport
    {
        public const int DefaultHostPort = 47777;
        public const int DefaultClientPort = 47778;

        private readonly int _listenPort;
        private readonly string _remoteIp;
        private readonly int _remotePort;

        private UdpClient _udp;
        private IPEndPoint _remoteEndPoint;
        private RivalProfile _localProfile;
        private RivalProfile _remoteProfile;
        private DuelSnapshot _latestRemote;
        private bool _hasRemotePacket;
        private int _localSabotageSeq;
        private int _lastRemoteSabotageSeq;
        private bool _pendingSabotageFlag;

        public bool IsConnected { get; private set; }
        public RivalProfile RemoteProfile { get { return _remoteProfile; } }

        public LanUdpTransport(int listenPort, string remoteIp, int remotePort)
        {
            _listenPort = listenPort;
            _remoteIp = string.IsNullOrEmpty(remoteIp) ? "127.0.0.1" : remoteIp;
            _remotePort = remotePort;
        }

        public void StartSession(int roomSeed, RivalProfile localProfile)
        {
            StopSession();
            _localProfile = localProfile;
            _remoteProfile = new RivalProfile
            {
                Name = "LAN Rival",
                AvatarIndex = 1,
                Elo = 1000,
                SkillFactor = 1f
            };
            _latestRemote = new DuelSnapshot { IsAlive = true, Balls = 25 };
            _hasRemotePacket = false;
            _localSabotageSeq = 0;
            _lastRemoteSabotageSeq = 0;
            _pendingSabotageFlag = false;

            try
            {
                _udp = new UdpClient(_listenPort);
                _udp.Client.Blocking = false;
                IPAddress ip = IPAddress.Parse(_remoteIp);
                _remoteEndPoint = new IPEndPoint(ip, _remotePort);
                IsConnected = true;

                // Send initial hello packet
                SendSnapshot(new DuelSnapshot { Score = 0, Distance = 0f, Balls = 25, IsAlive = true, SabotageCounter = 0 }, false);
            }
            catch
            {
                IsConnected = false;
                StopSession();
            }
        }

        public void Step(float dt)
        {
            if (_udp == null) return;
            try
            {
                while (_udp.Available > 0)
                {
                    IPEndPoint sender = new IPEndPoint(IPAddress.Any, 0);
                    byte[] data = _udp.Receive(ref sender);
                    if (MultiplayerPacket.TryDeserialize(data, out MultiplayerPacket pkt))
                    {
                        _remoteProfile.Name = pkt.PlayerName;
                        _remoteProfile.AvatarIndex = pkt.AvatarIndex;
                        _remoteProfile.Elo = pkt.Elo;

                        _latestRemote = new DuelSnapshot
                        {
                            Score = pkt.Score,
                            Distance = pkt.Distance,
                            Balls = pkt.Balls,
                            IsAlive = pkt.IsAlive,
                            SabotageCounter = pkt.SabotageCounter
                        };

                        if (pkt.SabotageCounter > _lastRemoteSabotageSeq)
                        {
                            _lastRemoteSabotageSeq = pkt.SabotageCounter;
                            _pendingSabotageFlag = true;
                        }
                        _hasRemotePacket = true;
                    }
                }
            }
            catch
            {
                // Ignore transient UDP socket errors during non-blocking poll
            }
        }

        public void SendSnapshot(DuelSnapshot local, bool triggerSabotage)
        {
            if (_udp == null || _remoteEndPoint == null) return;
            if (triggerSabotage) _localSabotageSeq++;

            MultiplayerPacket pkt = new MultiplayerPacket
            {
                PlayerName = _localProfile.Name,
                AvatarIndex = _localProfile.AvatarIndex,
                Elo = _localProfile.Elo,
                Score = local.Score,
                Distance = local.Distance,
                Balls = local.Balls,
                IsAlive = local.IsAlive,
                SabotageCounter = _localSabotageSeq
            };

            try
            {
                byte[] bytes = pkt.Serialize();
                _udp.Send(bytes, bytes.Length, _remoteEndPoint);
            }
            catch
            {
                // Ignore transient UDP send failures
            }
        }

        public bool PollRemote(out DuelSnapshot remote, out bool receivedSabotage)
        {
            remote = _latestRemote;
            receivedSabotage = _pendingSabotageFlag;
            _pendingSabotageFlag = false;
            bool had = _hasRemotePacket;
            _hasRemotePacket = false;
            return had;
        }

        public void StopSession()
        {
            IsConnected = false;
            if (_udp != null)
            {
                try { _udp.Close(); } catch { }
                _udp = null;
            }
        }
    }
}
