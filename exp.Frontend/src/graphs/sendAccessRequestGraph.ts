export const getSendAccessQuery = (lang = 'en') => `
{
  findSentAccessRequestSingleton {
    data {
      title {
        ${lang}
      }
      message {
        ${lang}
      }
      btn {
        ${lang}
      }
        accessRequestSent{
        ${lang}
        }
    }
  }
}
`
