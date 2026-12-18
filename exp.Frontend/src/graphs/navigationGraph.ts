export const getNavigationQuery = (lang = 'en') => `
{
  findNavigationSingleton{
    data{
      items{
        ${lang}{
          ... on NavItemComponent{
            title
            id
          }
        }
      }
      actionButton1 {
        ${lang} {
          ... on LinkComponentComponent {
            name
            link
          }
        }
      }
    }
  }
}
  
`
