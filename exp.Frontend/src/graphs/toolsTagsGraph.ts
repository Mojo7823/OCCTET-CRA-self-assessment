export const getToolsTagsQuery = (lang = 'en') => `
{
  queryToolsTagsContents{
    data{
      tag{
        ${lang}
      }
    }
  }
}
  
`
