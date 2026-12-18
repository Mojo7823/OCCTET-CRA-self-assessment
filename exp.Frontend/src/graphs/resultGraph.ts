export const getResultQuery = (lang = 'en') => `
{
  findResultComponentSingleton {
    data {
      scoreLabel {
        ${lang}
      }
      suggestionsLabel {
        ${lang}
      }
      resultLabel{
        ${lang}
      }
      resultsLabel{
        ${lang}
      }
    }
  }
}
  
`;