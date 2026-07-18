namespace WebAPIAuth.GenericResponses
{
    public class ResponseResultV2<T>
    {
        public T? Data { get; set; }
        public string? Message { get; set; }
        public bool? Status { get; set; }
        public string? apiversion { get; set; } = null;


        public static ResponseResultV2<T> Success(T? data, string? message)
        {
            var responseSucess = new ResponseResultV2<T>()
            {
                Status = true,
                Message = message,
                apiversion = "v2",
                Data = data,
            };
            return responseSucess;

        }

        public static ResponseResultV2<T> Failure(T? data, string? message)
        {
            var reponseFailure = new ResponseResultV2<T>
            {
                Status = false,
                Message = message,
                Data = data,
            };
            return reponseFailure;
        }
    }
}
