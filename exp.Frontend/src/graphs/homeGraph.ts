export const getHomePageQuery = (lang = 'en') => `
{
  findHomePageSingleton {
    data {
      section1 {
        ${lang} {
          ... on HeaderpageComponent {
            title
            title2
            description
            arrowBtnMessage
            actionBtnMessage
            messageInvalidCode
            orText
          }
        }
      }
      section2 {
        ${lang} {
          ... on RichtextComponent {
            textContent
          }
          ... on ToolsCarouselSectionComponent {
            items {
              toolImage {
                id
              }
              text
            }
          }
        }
      }
      section4 {
        ${lang} {
          ... on CollapseSectionComponent {
            text {
              textContent
            }
            items {
              title
              content {
                textContent
              }
              id
            }
            id
          }
          ... on BtnSimpleComponent {
            plainText
          }
          ... on ImageComponent {
            simpleImage {
              id
            }
          }
        }
      }
      section5 {
        ${lang} {
          ... on CardsSectionComponent {
            title {
              textContent
            }
            items {
              startLabel
              registerLabel
              startButton
              registerButton
            }
          }
        }
      }
      section6 {
        ${lang} {
          ... on BulletSectionComponent {
            text {
              textContent
            }
            items {
              item
            }
          }
        }
      }
      section7 {
        ${lang} {
          ... on RichtextComponent {
            textContent
          }
          ... on BtnSimpleComponent {
            plainText
          }
          ... on VideoComponent {
            videoImage {
              id
            }
              videoLink
          }
          ... on MessageComponent{
            message
          }  
        }
      }
      section8 {
        ${lang} {
          ... on CollapseSectionComponent {
            text {
              textContent
            }
            items {
              title
              content {
                textContent
              }
              id
            }
            id
          }
        }
      }
      section9 {
        ${lang} {
          ... on RichtextComponent {
            textContent
          }
          ... on LinkComponentComponent {
            name
            link
          }
          ... on ImageComponent {
            simpleImage {
              id
            }
          }
        }
      }
      section10 {
        ${lang} {
          ... on CarouselSectionComponent {
            text {
              textContent
            }
            items {
              ... on PartnersCarouselList {
                data {
                  link {
                    iv
                  }
                  itemImage {
                  iv {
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
  }
}
`
