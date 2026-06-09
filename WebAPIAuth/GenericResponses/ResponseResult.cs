namespace WebAPIAuth.GenericResponses
{
    public class ResponseResult<T>
    {
        public T? Data { get; set; }
        public string? Message {  get; set; }
        public bool? Status { get; set; }


        public static ResponseResult<T> Success(T? data, string? message)
        {
            var responseSucess = new ResponseResult<T>()
            {
                Status = true,
                Message = message,
                Data = data,
            };
            return responseSucess;
            
        }

        public static ResponseResult<T> Failure(T? data, string Message)
        {
            var reponseFailure = new ResponseResult<T>
            {
                Status = false,
                Message = Message,
                Data = data,
            };
            return reponseFailure;
        }
    }
}
