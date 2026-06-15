using MessagePack;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MiddlewareHandshake.Models;
using System.Security.Cryptography;
using System.Text;

namespace MiddlewareHandshake.Filters
{
    public class SecureResponseFilter : ResultFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext context)
        {
            try
            {
                string sessionId = context.HttpContext.Items["SessionId"]?.ToString();
                if (string.IsNullOrWhiteSpace(sessionId))
                {
                    context.Result = new UnauthorizedObjectResult("Session Missing");
                    return;
                }

                if (!SessionStore.Sessions.TryGetValue(sessionId,out byte[] aesKey))
                {
                    context.Result = new UnauthorizedObjectResult("Invalid Session");
                    return;
                }

                //Read Controller Response
                if (context.Result is OkObjectResult okResult)
                {
                    string responseText = okResult.Value?.ToString() ?? "";

                    byte[] plaintext = Encoding.UTF8.GetBytes(responseText);
                    byte[] nonce = RandomNumberGenerator.GetBytes(12);
                    byte[] ciphertext = new byte[plaintext.Length];
                    byte[] tag = new byte[16];

                    using (var aes = new AesGcm(aesKey))
                    {
                        aes.Encrypt(nonce, plaintext, ciphertext, tag);
                    }


                    //Create Secure Response
                    var secureResponse =
                        new SecureApiResponse
                        {
                            nonce = nonce,
                            ciphertext = ciphertext,
                            tag = tag
                        };

                    byte[] responseBytes = MessagePackSerializer.Serialize(secureResponse);
                    context.Result = new FileContentResult(responseBytes,"application/x-msgpack");
                }
            }
            catch (Exception ex)
            {
                context.Result = new BadRequestObjectResult(ex.ToString());
            }
        }
    }
}