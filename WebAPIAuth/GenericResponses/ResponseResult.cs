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
                Data = data,
                Message = message,
                Status = true
            };
            return responseSucess;
            
        }

        public static ResponseResult<T> Failure(T? data, string Message)
        {
            var reponseFailure = new ResponseResult<T>
            {
                Data = data,
                Message = Message,
                Status = false
            };
            return reponseFailure;
        }
    }
}
