export const getPrivacyPolicyQuery = (lang = 'en') => `
{
 findPrivacyPolicyPageSingleton {
    data {
      page {
        ${lang} {
          ... on SimplePageComponent {
            title
            subtitle 
            text {
              textContent
            }
          }
        }
      }
    }
  }
}
`
