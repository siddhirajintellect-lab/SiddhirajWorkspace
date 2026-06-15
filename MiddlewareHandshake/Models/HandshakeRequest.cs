using MessagePack;

namespace MiddlewareHandshake.Models
{
    public class HandshakeRequest
    {
        public string client_public_key { get; set; }
    }

    [MessagePackObject]
    public class  HandshakeRequestMessagePack
    {
        [Key(0)]
        public byte[] client_public_key { get; set; }
    }

    [MessagePackObject]
    public class SecureApiRequest
    {
        [Key(0)]
        public string session_id { get; set; }

        [Key(1)]
        public byte[] nonce { get; set; }

        [Key(2)]
        public byte[] ciphertext { get; set; }

        [Key(3)]
        public byte[] tag { get; set; }
    }
}
