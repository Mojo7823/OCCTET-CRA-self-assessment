namespace exp.Infrastructure.Entities
{
    public partial class Survey
    {
        public SurveyTranslation? Translation
        => SurveyTranslations?.FirstOrDefault();

        public string? Description
            => Translation?.Description;

        public string? Name
            => Translation?.Name;

        public string? Image
            => Translation?.Image;
    }

}   
