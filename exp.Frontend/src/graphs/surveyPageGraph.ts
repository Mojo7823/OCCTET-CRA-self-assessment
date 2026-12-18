export const getSurveyPageQuery = (lang = 'en') => `
{
  findSurveyPageSingleton {
    data {
      allQuestionsRequiredMessage {
        ${lang}
      }
      maturityLevelText{
        ${lang}
      }
      annexesBtn {
        ${lang}
      }
      closeBtn {
        ${lang}
      }
      surveySubmittedMsg {
        ${lang}
      }
        saveBtn {
        ${lang}
      }
        submitBtn {
        ${lang}
      }
        progress{
        ${lang}{
          ... on ProgressStatusComponent{
            inProgress
            finished
          }
        }
      }
      oxyCantAnswer{
        ${lang}
      }
      resultOxyPrompt0A{
        ${lang}
      }resultOxyPrompt0B{
        ${lang}
      }
      resultOxyPrompt1A{
        ${lang}
      }
      resultOxyPrompt1B{ 
      	${lang}
      }
      resultOxyPrompt2{
        ${lang}
      }
      resultOxyPrompt3{
        ${lang}
      }
        sendQuestionOxy1A{
        ${lang}
      }
      sendQuestionOxy1B{
        ${lang}
      }
      sendQuestionOxy1C{
        ${lang}
      }
      textComponentPlaceholder{
        ${lang}
      }
        textRetakeDataCollectionSurvey{
        ${lang}
        }
        check {
        ${lang} {
          ... on CheckComponentComponent {
            otherAnswer
            otherPlaceholder
          }
        }
      }
        validation{
        ${lang}{
          ... on ValidationSurveyComponent{
            fieldRequired
            other
          }
        }
      }
    }
  }
}
`
