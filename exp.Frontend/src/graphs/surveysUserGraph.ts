export const getSurveysUserQuery = (lang = 'en') => `
{
  findSurveysPageSingleton {
    data {
      title {
        ${lang}{
          textContent
        }
      }
      card {
        ${lang} {
          title
          text {
            textContent
          }
          btn {
            plainText
          }
        }
      }
      dropdownQuestions {
        ${lang} {
          ... on DropdownQuestionsComponent {
            placeholder
            itemsDropdown {
              ... on DropdownSectionWithTitleComponent {
                title
                items {
                  data {
                    question {
                      ${lang}
                    }
                    answer {
                      ${lang} {
                        textContent
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
      stepWord {
        ${lang}
      }
      buttonsSurveys {
        ${lang} {
          ... on BtnComplexComponent {
            startBtn
            startLabel
            continueBtn
            continueLabel
            seeHistoryBtn
            seeHistoryLabel
            startNewVersionBtn
            startNewVersionLabel
          }
        }
      }
        askOxyQuestion{
        ${lang}{
          msg1
          msg2
        }
      }
        oxyCantAnswer{
          ${lang}
        }
          dataColectionBtn{
          ${lang}
          }
          dataCollectionFinishBtn{
          ${lang}
          }
          dataColectionContinueBtn{
          ${lang}
          }
          dataColectionNewVersionBtn{
          ${lang}
          }
      newSurveyVersionAvailable{
        ${lang}{
          ... on RichtextComponent{
            textContent
          }
        }
      }
        
    }
  }
}
`
