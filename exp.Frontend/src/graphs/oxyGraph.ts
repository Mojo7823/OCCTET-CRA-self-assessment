export const getOxyQuery = (lang = 'en') => `
{
   findOxyModalSingleton{
    data{
      helloMessage{
        ${lang}
      }
      formattingRules{
        ${lang}
      }
      welcomeMessage{
       ${lang}
      }
      welcomeMessageDescription{
       ${lang}
      }
      searchText{
       ${lang}
      }
       placeholderText{
        ${lang}
       }
        clearSuggested{
        ${lang}
        }
      items {
        iv {
          ... on OxyAnimationIcons {
            data {
              title {
                ${lang}
              }
              label{
                ${lang}
              }
              description{
                ${lang}
              }
              iconImage{
                iv{
                  id
                }
              }
              
            }
          }
        }
      
        
      }
    }
  }
  
}
`
