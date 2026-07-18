using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Session;
using MiddlewareHandshake.Filters;
using MiddlewareHandshake.Helpers;
using MiddlewareHandshake.Models;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace MiddlewareHandshake.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly X509Certificate2 _certificate;
        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;

            _certificate = new X509Certificate2(
                "Certificate/STAR_sajagonline_com.pfx",
                _configuration["AppSettings:Pfxpassword"]);
        }
        //MessagePack
        [HttpPost("handshake/init")]
        public IActionResult Init([FromBody] HandshakeRequestMessagePack request)
        {
            try
            {
                //Creation of aes key in server side using ECDH algorithm.

                byte[] clientPubKey = request.client_public_key;
                using var serverEcdh = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256); //Will create public key and private key
                byte[] serverPublicKey = serverEcdh.PublicKey.ExportSubjectPublicKeyInfo(); //Extraction of public key

                using var clientEcdh = ECDiffieHellman.Create();   //Impoert client's public key It is saying use this client public key.
                clientEcdh.ImportSubjectPublicKeyInfo(clientPubKey, out _);

                byte[] sharedSecret = serverEcdh.DeriveKeyMaterial(clientEcdh.PublicKey);  //server_private + client_public
                                                                                           //byte[] aesKey = SHA256.HashData(sharedSecret);

                byte[] salt = System.Text.Encoding.UTF8.GetBytes("JIO_FIXED_SALT_2026");
                byte[] info = System.Text.Encoding.UTF8.GetBytes("MiddlewareHandshake_AES256");
                byte[] aesKey = HkdfHelper.DeriveKey(sharedSecret,salt,info,32);

                string sessionId = Guid.NewGuid().ToString();
                SessionStore.Sessions[sessionId] = aesKey;



                using var rsa = _certificate.GetRSAPrivateKey();

                byte[] signatureBytes = rsa.SignData(
                    serverPublicKey,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pkcs1
                );

                //string signature = Convert.ToBase64String(signatureBytes);
                var response = new HandshakeResponseMessagePack
                {
                    session_id = sessionId,
                    server_public_key = serverPublicKey,
                    signature = signatureBytes,
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    ex.Message,
                    ex.StackTrace,
                    Inner = ex.InnerException?.Message
                });
            }
        }


        [HttpPost("secure-message")]
        [SecureRequestFilter]
        [SecureResponseFilter]
        public IActionResult SecureMessage()
        {
            string clientMessage = HttpContext.Items["DecryptedRequest"]?.ToString();
            Console.WriteLine( $"Client Message: {clientMessage}");
            return Ok("message from server");
        }
    }
}