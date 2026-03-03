namespace ScratchManager.Application.Shared
{
    public class Response<T>
    {

        public bool Success { get; set; }

        public string? Message { get; set; }

        public List<string>? Detail { get; set; }

        public T? Result { get; set; }

    }
}
