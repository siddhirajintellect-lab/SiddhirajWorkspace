using MessagePack;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MiddlewareHandshake.Models;
using System.Security.Cryptography;
using System.Text;

namespace MiddlewareHandshake.Filters
{
    public class SecureRequestFilter : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            try
            {            
                using var ms = new MemoryStream(); //Read Request Body              
                await context.HttpContext.Request.Body.CopyToAsync(ms);

                byte[] requestBytes = ms.ToArray();
                SecureApiRequest secureRequest = MessagePackSerializer.Deserialize<SecureApiRequest>(requestBytes);

                if (!SessionStore.Sessions.TryGetValue(secureRequest.session_id, out byte[] aesKey))
                {
                    context.Result = new UnauthorizedObjectResult("Invalid Session");
                    return;
                }

                byte[] plaintextBytes = new byte[secureRequest.ciphertext.Length];
                using (var aes = new AesGcm(aesKey))
                {
                    aes.Decrypt(secureRequest.nonce, secureRequest.ciphertext, secureRequest.tag, plaintextBytes);
                }
                string plaintext = Encoding.UTF8.GetString(plaintextBytes);

                //Store In HttpContext
                context.HttpContext.Items["DecryptedRequest"] = plaintext;
                context.HttpContext.Items["SessionId"] = secureRequest.session_id;

                await next();
            }
            catch (Exception ex)
            {
                context.Result = new BadRequestObjectResult(ex.ToString());
            }
        }
    }
}