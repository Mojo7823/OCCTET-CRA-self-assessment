export const getMaturityLevelsQuery = (lang = 'en') => `
{
  queryMaturityLevelsByScoreContents {
    data {
      name {
        ${lang}
      }
      interval {
        iv
      }
    }
  }
} 
`
