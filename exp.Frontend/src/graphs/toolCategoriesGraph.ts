export const getToolCategoriesQuery = (lang = 'en') => `
{
  queryToolCategoriesContents {
    data {
      name {
        ${lang}
      }
      key {
        iv
      }
      order {
        iv
      }
    }
  }
}
  
`
