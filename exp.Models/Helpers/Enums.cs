namespace exp.Models.Helpers
{
    public class Enums
    {
        public static class QuestionTypes
        {
            private const string check = "Single choice";
            private const string multipleChoice = "Multiple choice";
            private const string text = "Text";

            public static string MultipleChoice => multipleChoice;
            public static string Check => check;
            public static string Text => text;          
        }
        public static class SurveyTypes
        {
            private const string score = "score";
            private const string ruleCheck = "rule_check";

            public static string RuleCheck => ruleCheck;
            public static string Score => score;
        }
       
        //public static class SurveysEnum
        //{
        //    private const int awarenessId = 3;
        //    private const int selfQualificationId = 7;
        //    private const int maturityId = 8;

        //    public static int AwarenessId = awarenessId;
        //    public static int SelfQualificationId = selfQualificationId;
        //    public static int MaturityId = maturityId;
        //}
        public static class ContentTagsEnum
        {
            private const string cra_familiarity = "cra_familiarity";
            private const string awareness_survey = "awareness";
            private const string maturity_survey = "maturity";
            private const string collection_survey = "collection";

            public static string CraFamiliarity = cra_familiarity;
            public static string AwarenessSurvey = awareness_survey;
            public static string MaturitySurvey = maturity_survey;
            public static string CollectionSurvey = collection_survey;
        }
        public static class CompanySizeLabels
        {
            public static readonly List<string> Labels = new List<string>
            {
                {  "micro" },
                {  "small" },
                {  "medium" },
                {  "large" }
            };
        }
        public static class QuestionForReport
        {
            private const int craFamiliarityId = 51;
            
            public static int CraFamiliarityId  = craFamiliarityId; 
        }

    }
}
