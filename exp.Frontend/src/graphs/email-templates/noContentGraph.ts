export const getNoContentQuery = (lang = 'en') => `
{
  findNoContentSingleton{
    data{
      noContent{
        ${lang}
      }
    }
  }
}
`
