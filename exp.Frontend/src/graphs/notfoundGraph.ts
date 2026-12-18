export const getNotFoundQuery = (lang = 'en') => `
{
  findNotFoundSingleton{
    data{
      text{
        ${lang}
      }
    }
  }
}
  
`;