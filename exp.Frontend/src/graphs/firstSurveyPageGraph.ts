export const getSurveyPageQuery = (lang = 'en') => `
{
  findSurveyPageSingleton {
    data {
      allQuestionsRequiredMessage {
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
      
    }
  }
}
`
