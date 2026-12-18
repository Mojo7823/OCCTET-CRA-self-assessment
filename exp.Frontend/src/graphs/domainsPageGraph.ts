export const getDomainsQuery = (lang = 'en') => `
{
 findDomainsPageSingleton {
    data {
      page {
        ${lang} {
          ... on SimplePageComponent {
            title
            subtitle
            text {
              textContent
            }
            searchPlaceholder
            notFoundMessage
          }
        }
      }
    }
  }
}
`
