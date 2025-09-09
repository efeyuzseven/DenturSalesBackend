using System.Text.Json.Serialization;

namespace D1Tech.Dentur.Shared.DTOs
{
    public class Response<T>
    {
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public T Data { get; private set; }

        public int StatusCode { get; private set; }

        [JsonIgnore]
        public bool IsSuccess { get; private set; }

        public string Message { get; private set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ErrorDto Error { get; private set; }

        public static Response<T> Success(T data, int statusCode)
        {
            return new Response<T> { Data = data, StatusCode = statusCode, Error = default, IsSuccess = true };
        }

        public static Response<T> Success(T data, int statusCode, string message)
        {
            return new Response<T> { Data = data, StatusCode = statusCode, Message = message, Error = default, IsSuccess = true };
        }

        public static Response<T> Success(int statusCode)
        {
            return new Response<T> { Data = default, StatusCode = statusCode, Error = default, IsSuccess = true };
        }

        public static Response<T> Fail(ErrorDto error, int statusCode)
        {
            return new Response<T> { StatusCode = statusCode, Error = error, IsSuccess = false };
        }

        public static Response<T> Fail(string errorMessage, int statusCode, bool isShow)
        {
            var error = new ErrorDto(errorMessage, isShow);
            return new Response<T> { StatusCode = statusCode, Error = error, IsSuccess = false };
        }

        public static Response<NoDataDto> Fail(string v1, int v2)
        {
            throw new NotImplementedException();
        }
    }
}