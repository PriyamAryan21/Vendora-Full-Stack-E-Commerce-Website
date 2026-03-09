namespace server.Dto
{
    public class ResponseDto
    {
        public string Message { get; set; } = "Success";

        public bool isSuccessed { get; set; } = true;

        public Object Data { get; set; } = null;
    }
}
