export const getLanguagesQuery = (lang = 'en') => `
{
  queryLanguagesContents {
    data {
      code {
        iv
      }
      flagImage {
        iv {
          id
        }
      }
    }
  }
}
  
`;