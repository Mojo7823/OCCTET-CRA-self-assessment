export const getToolsFunctionalitiesQuery = (lang = 'en') => `
{
  queryToolsFunctionalitiesContents{
    data{
      tag{
        ${lang}
      }
    }
  }
}
  
`
