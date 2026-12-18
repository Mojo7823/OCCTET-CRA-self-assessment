export const getEmailConfirmedQuery = (lang = 'en') => `
{
  findEmailConfirmedPageSingleton {
    data {
      title {
        ${lang}
      }
      subtitle {
        ${lang}
      }
      savedTo {
        ${lang}
      }
      savedToDescription {
        ${lang}
      }
      emailAlreadyConfirmed {
        ${lang}
      }
      needCodeAgain {
        ${lang}
      }
      resendCodeBtn {
        ${lang}
      }
      copiedClipboard {
        ${lang}
      }
      codeResentMsg {
        ${lang}
      }
    }
  }
}
  
`;