export const getServicesListQuery = (lang = 'en') => `
{
  queryServicesListContents {
    data {
      toolImage {
        iv {
          id
        }
      }
      title {
        ${lang}
      }
      description {
        ${lang}
      }
      tags {
        ${lang} {
          tag
        }
      }
      tags2 {
        ${lang} {
          tag
        }
      }
      organizationalNeeds {
        ${lang} {
          data {
            title {
              ${lang}
            }
          }
        }
      }
    }
  }
}
  
`
