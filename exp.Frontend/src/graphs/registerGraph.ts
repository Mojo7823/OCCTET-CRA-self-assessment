export const getRegisterQuery = (lang = 'en') => `
{

findRegisterSectionSingleton{
    data{
      register{
        ${lang}{
          ... on RegisterCompany{
            data{
              title {
        ${lang}
      }
      companyName {
        ${lang} {
          ... on InputComponent {
            label
            placeholder
          }
        }
      }
      companyNumber {
        ${lang} {
          ... on InputComponent {
            label
            placeholder
          }
        }
      }
      companyVatNote {
        ${lang} {
          textContent
        }
      }
        
      websiteUrl {
        ${lang} {
          ... on InputComponent {
            label
            placeholder
          }
        }
      }
      country {
        ${lang} {
          ... on InputComponent {
            label
            placeholder
          }
        }
      }
      companySize {
        ${lang} {
          ... on DropdownComponent {
            label
            placeholder
            itemsDropdown {
              item
            }
          }
        }
      }
      businessSectors {
        ${lang} {
          ... on InputComponent {
            label
            placeholder
          }
        }
      }
      businessSectorNote {
        ${lang} {
          textContent
        }
      }
      selectCountriesWhereSale {
        ${lang} {
          ... on InputComponent {
            label
            placeholder
          }
        }
      }
      selectCountriesWhereSaleNote {
        ${lang}
      }
      contactPerson {
        ${lang} {
          ... on InputComponent {
            label
            placeholder
          }
        }
      }
      contactEmail {
        ${lang} {
          ... on InputComponent {
            label
            placeholder
          }
        }
      }
      role {
        ${lang} {
          ... on InputComponent {
            label
            placeholder
          }
        }
      }
      legalRepresentativeNote {
        ${lang}
      }
      consentMessage {
        ${lang} {
          textContent
        }
      }
      blueSideText {
        ${lang} {
          textContent
        }
      }
      blueSideBtnMsg {
        ${lang}
      }
      codeInvalidError {
        ${lang}
      }
      orText {
        ${lang}
      }
      btnText {
        ${lang}
      } 

       validations {
        ${lang} {
          ... on RegisterValidationComponent {
            companyName {
              requiredField
              maxValueRequired
              minValueRequired
            }
            companyNumber {
              requiredField
            }
            websiteUrl {
              requiredField
              invalidUrl
            }
            country {
              requiredField
            }
            companySize {
              requiredField
            }
            businessSectors {
              requiredField
              selectAtLeastOneElement
            }
            countriesWhereSale {
              selectCountry
            }
            contactPerson {
              requiredField
              maxValueRequired
              minValueRequired
            }
            contactEmail {
              requiredField
              maxValueRequired
              invalidEmailAddress
            }
            role {
              requiredField
              maxValueRequired
              minValueRequired
            }
            agreement{
              agreement
            }
              
          }
        }
      }
        registerRequestSent{
                ${lang}
              }
              checkEmail{
                ${lang}
              }
              waitAdministratorConfirmation{
                ${lang}
              }
                organisationAlreadyExists{
                ${lang}
              }
              okBtnText{
                ${lang}
              }
            }
          }
        }
      }
    }
  }








  
}
`
