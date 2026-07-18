using MessagePack;
using MiddlewareHandshake.Helpers;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

[MessagePackObject]
public class HandshakeRequest
{
    [Key(0)]
    public byte[] client_public_key { get; set; }
}

[MessagePackObject]
public class HandshakeResponse
{
    [Key(0)]
    public string session_id { get; set; }

    [Key(1)]
    public byte[] server_public_key { get; set; }

    [Key(2)]
    public byte[] signature { get; set; }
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


class Program
{
    static async Task Main()
    {
        try
        {
            //====================================Calling handshake API==========================================
            using var clientEcdh = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
            byte[] clientPublicKey = clientEcdh.PublicKey.ExportSubjectPublicKeyInfo();

            var requestObj = new HandshakeRequest
            {
                client_public_key = clientPublicKey
            };

            byte[] requestBytes = MessagePackSerializer.Serialize(requestObj);

            using var client = new HttpClient();
            var content = new ByteArrayContent(requestBytes);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/x-msgpack");

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-msgpack"));

            HttpResponseMessage response = await client.PostAsync("https://localhost:7225/api/Auth/handshake/init",content);
            byte[] responseBytes = await response.Content.ReadAsByteArrayAsync();

            HandshakeResponse handshakeResponse =  MessagePackSerializer.Deserialize<HandshakeResponse>(responseBytes);



            //========================VERIFY SIGNATURE HERE===========================================

            string certPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Certificate",
                "STAR_sajagonline_com.cer");

            var cert = new X509Certificate2(certPath);
            using var rsa = cert.GetRSAPublicKey();

            bool isValid = rsa.VerifyData(
                handshakeResponse.server_public_key,
                handshakeResponse.signature,
                HashAlgorithmName.SHA256,
                RSASignaturePadding.Pkcs1
            );


            if (!isValid)
            {
                throw new Exception("Server signature verification failed");
            }

            Console.WriteLine("Server signature verified successfully.");
            Console.WriteLine($"Handshaking successful");

            string sessionId = handshakeResponse.session_id;

            //==============Creationof shared secret using server public key and client private key====================

            using var serverEcdh = ECDiffieHellman.Create();
            serverEcdh.ImportSubjectPublicKeyInfo(handshakeResponse.server_public_key,out _);
            
            byte[] sharedSecret = clientEcdh.DeriveKeyMaterial(serverEcdh.PublicKey);
            byte[] salt = System.Text.Encoding.UTF8.GetBytes("JIO_FIXED_SALT_2026");
            byte[] info = System.Text.Encoding.UTF8.GetBytes("MiddlewareHandshake_AES256");

            byte[] aesKey = HkdfHelper.DeriveKey(sharedSecret, salt, info, 32);


            
            
            //======================Secure message API call=========================================

            string message = "HELLO from CLIENT";
            byte[] plaintext = System.Text.Encoding.UTF8.GetBytes(message);
            
            byte[] nonce = RandomNumberGenerator.GetBytes(12);
            byte[] ciphertext = new byte[plaintext.Length];
            byte[] tag = new byte[16];

            using (var aes = new AesGcm(aesKey))
            {
                aes.Encrypt(nonce, plaintext, ciphertext, tag);
            }

            var secureRequest = new SecureApiRequest
            {
                session_id = sessionId,
                nonce = nonce,
                ciphertext = ciphertext,
                tag = tag
            };

            byte[] secureRequestBytes = MessagePackSerializer.Serialize(secureRequest);     
            var secureContent = new ByteArrayContent(secureRequestBytes);
            secureContent.Headers.ContentType = new MediaTypeHeaderValue("application/x-msgpack");

            HttpResponseMessage secureResponse = await client.PostAsync("https://localhost:7225/api/Auth/secure-message", secureContent);
            byte[] secureResponseBytes = await secureResponse.Content.ReadAsByteArrayAsync();



           //=======================================Decrypting the response from server=========================================
           
            SecureApiResponse secureApiResponse = MessagePackSerializer.Deserialize<SecureApiResponse>(secureResponseBytes);
            byte[] responsePlaintext = new byte[secureApiResponse.ciphertext.Length];

            using (var aes = new AesGcm(aesKey))
            {
                aes.Decrypt( secureApiResponse.nonce, secureApiResponse.ciphertext, secureApiResponse.tag, responsePlaintext);
            }

            string serverMessage = System.Text.Encoding.UTF8.GetString(responsePlaintext);

            Console.WriteLine($"Server Response with decryption: {serverMessage}");
            Console.ReadKey();
        }
        
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.ReadKey();
    }
}