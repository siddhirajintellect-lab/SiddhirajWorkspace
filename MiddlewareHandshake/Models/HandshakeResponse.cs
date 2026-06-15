using MessagePack;

namespace MiddlewareHandshake.Models
{
    public class HandshakeResponse
    {
        public string session_id { get; set; }
        public string server_public_key { get; set; }
        public string signature { get; set; }
        public string salt { get; set; }
    }
    [MessagePackObject]
    public class  HandshakeResponseMessagePack
    {
        [Key(0)]
        public string session_id { get; set; }

        [Key(1)]
        public byte[] server_public_key { get; set; }

        [Key(2)]
        public byte[] signature { get; set; }

    }

    [MessagePackObject]
    public class SecureApiResponse
    {
        [Key(0)]
        public byte[] nonce { get; set; }

        [Key(1)]
        public byte[] ciphertext { get; set; }

        [Key(2)]
        public byte[] tag { get; set; }
    }
}
