export const getToolsQuery = (lang = 'en') => `
{
  findToolsSingleton {
    data {
      section1 {
        ${lang} {
          ... on HeaderpageGeneralComponent {
            title
            title2
            description
            label
          }
        }
      }
      section2 {
        ${lang} {
          ... on CardsToolsSectionComponent {
            title
            cardsBtnText
            cardCategory1text
            useCasesText
          }
        }
      }
      cards {
        iv {
          ... on CardTool {
            id
            data {
              toolImage {
                iv {
                  id
                }
              }
              category {
                iv {
                  ... on ToolCategories {
                    data {
                      key {
                        iv
                      }
                      name {
                        ${lang}
                      }
                    }
                  }
                }
              }
              title {
                ${lang}
              }
              description {
                ${lang}
              }
              functionalities {
                iv {
                  data {
                    tag {
                      ${lang}
                    }
                  }
                }
              }
              tags {
                iv {
                  data {
                    tag {
                      ${lang}
                    }
                  }
                }
              }
              useCases {
                ${lang}
              }
              textContent {
                ${lang} {
                  html
                }
              }
              links {
                iv {
                  name
                  link
                }
              }
              mainLink {
                iv {
                  name
                  link
                }
              }
            }
          }
        }
      }
      msgNotFound{
        ${lang}
      }
      filters {
        ${lang} {
          ... on DropdownComponent {
            label
            placeholder
            itemsDropdown {
              item
              key
            }
          }
        }
      }
    }
  }
}
  
`
