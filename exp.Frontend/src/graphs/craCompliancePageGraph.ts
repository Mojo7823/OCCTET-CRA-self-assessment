export const getCraComplianceQuery = (lang = 'en') => `
{
 findCraCompliancePageSingleton {
    data {
      title {
        ${lang}
      }
      text {
        ${lang} {
          ... on RichtextComponent {
            textContent
          }
        }
      }
    }
  }
}
`
