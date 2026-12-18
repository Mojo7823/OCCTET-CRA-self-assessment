export const getNotFoundPageQuery = (lang = 'en') => `
  {
    findNotFoundPageSingleton {
      data {
        text {
          ${lang}
        }
        content {
          ${lang} {
            html
          }
        }
        btnText {
          ${lang}
        }
      }
    }
  }
`