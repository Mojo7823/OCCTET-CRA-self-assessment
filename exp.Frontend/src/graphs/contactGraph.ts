export const getContactQuery = (lang = 'en') => `
{
  queryContactUsContents {
    data {
      title {
        ${lang}
      }
      name {
        ${lang} {
          ... on InputComponent {
            label
            placeholder
          }
        }
      }
      email {
        ${lang} {
          ... on InputComponent {
            label
            placeholder
          }
        }
      }
      message {
        ${lang} {
          ... on InputComponent {
            label
            placeholder
          }
        }
      }
      getInTouch {
        ${lang}
      }
      socialMediaItems {
        ${lang} {
          iconImage {
            id
          }
          link
          name
        }
      }
      btnText {
        ${lang}
      }
      validations {
        ${lang} {
          ... on ContactValidationComponent {
            name {
              requiredField
              maxValueRequired
              minValueRequired
            }
            email {
              requiredField
              maxValueRequired
              minValueRequired
              invalidEmailAddress
            }
            message {
              requiredField
              maxValueRequired
              minValueRequired
              
            }
          }
        }
      }
        confirmSendMessage {
        ${lang}
      }
    }
  }
}
`
