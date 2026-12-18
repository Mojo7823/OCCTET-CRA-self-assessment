export const getSurveysHistoryQuery = (lang = 'en') => `
{
  findSurveyHistoryPageSingleton {
    data {
      startedDate {
        ${lang}
      }
      updatedDate {
        ${lang}
      }
      status {
        ${lang}
      }
      result {
        ${lang}
      }
      version {
        ${lang}
      }
      buttons {
        ${lang} {
          ... on BtnComplexComponent {
            startBtn
            continueBtn
            viewSurveyBtn
            startNewVersionBtn
          }
        }
      }
        progress{
        ${lang}{
          ... on ProgressStatusComponent{
            inProgress
            finished
          }
}}
        
    }
  }
}
`
