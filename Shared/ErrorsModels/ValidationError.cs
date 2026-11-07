namespace Shared.ErrorsModels
{
    public class ValidationError
    {

        public string Field { get; set; }

        public IEnumerable<string> Error { get; set; }
    }
} 