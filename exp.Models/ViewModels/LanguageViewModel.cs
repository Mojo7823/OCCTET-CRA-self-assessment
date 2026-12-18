namespace exp.Models.ViewModels
{
    public class LanguageViewModel
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Code { get; set; }
        public bool IsDefault { get; set; }
    }
    public class LanguageShortDetailsViewModel
    {
        public int Id { get; set; }
        public required string Code { get; set; }
    }
}
