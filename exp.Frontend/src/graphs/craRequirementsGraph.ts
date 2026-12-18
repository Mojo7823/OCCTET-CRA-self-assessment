export const getCraRequirementsQuery = (lang = 'en') => `
{
  findCraRequirementsSingleton{
    data{
      section1{
        ${lang}{
          ... on HeaderpageGeneralComponent{
            title
            title2
            description
            label
          }
        }
      }
      section2{
        ${lang}{
          ... on RichtextComponent{
            textContent
          }
          ... on ItemsTitleImageSectionComponent{
            items{
              itemImage{
                id
              }
              title
            }
          }
        }
      }
      section3{
        ${lang}{
          ... on RichtextComponent{
            textContent
          }
          ... on ItemsText1Text2SectionComponent{
            items{
              text1
              text2
            }
          }
        }
      }
      section4{
        ${lang}{
          ... on RichtextComponent{
            textContent
          }
        }
      }
      section5 {
        ${lang} {
          ... on RichtextComponent {
            textContent
          }
          ... on RowRichtextComponentComponent {
            cols {
              col1 {
                ... on RichtextComponent {
                  textContent
                }
              }
              col2 {
                ... on RichtextComponent {
                  textContent
                }
              }
            }
          }
        }
      }
      section6{
        ${lang}{
          ... on RichtextComponent{
            textContent
          }
          ... on CardsSectionComponent{
            title{
              ... on RichtextComponent{
                textContent
              }
            }
            items{
              ... on CardLabelsAndButtonsComponent{
                startLabel
                registerLabel
                startButton
                registerButton
              }
            }
            
          }
          ... on CardsFlipsSectionComponent{
            itemsFlip{
              title
              contentTag
              description
            }
          }
        }
      }
      section7{
        ${lang}{
          ... on RichtextComponent{
            textContent
          }
          ... on BtnSimpleComponent{
            plainText
          }
        }
      }
      section8{
        ${lang}{
          ... on RichtextComponent{
            textContent
          }
        }
      }
       section9{
        ${lang}{
          ... on RichtextComponent{
            textContent
          }
        }
      }
      section10 {
        ${lang} {
          ... on RichtextComponent {
            textContent
          }
          ... on ItemsRichtextSectionComponent {
            items {
              content {
                ... on RichtextComponent {
                __typename
                  textContent
                }
                ... on RowRichtextComponentComponent {
                __typename
                  cols {
                    col1 {
                      ... on RichtextComponent {
                        textContent
                      }
                    }
                    col2 {
                      ... on RichtextComponent {
                        textContent
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
      section11{
        ${lang}{
          ... on RichtextComponent{
            textContent
          }
          ... on BtnSimpleComponent{
            plainText
          }
          ... on ImageComponent{
            simpleImage{
              id
            }
          }
        }
      }
      
    }
  }
}
  
`
