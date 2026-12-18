export const getOrganisationSizesQuery = (lang = 'en') => `
{
  findOrganisationSizesSingleton {
    data {
      sizes{
        ${lang}{
          size
          textSize
        }
      }
    }
  }
}
  
`;