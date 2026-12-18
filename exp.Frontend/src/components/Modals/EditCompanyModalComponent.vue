<template>
  <div
    class="modal fade"
    id="editCompanyModal"
    tabindex="-1"
    aria-labelledby="exampleModalLabel"
    aria-hidden="true"
  >
    <div class="modal-dialog modal-dialog-centered">
      <div class="modal-content">
        <!-- {{ fields?.validations }} -->
        <Form
          @submit="EditCompany()"
          ref="editCompany"
          :validation-schema="schema"
          v-slot="{ errors }"
        >
          <div class="modal-header">
            <h5 class="modal-title" id="exampleModalLabel">{{ fields?.title }}</h5>
            <button
              type="button"
              class="btn-close"
              data-bs-dismiss="modal"
              aria-label="Close"
            ></button>
          </div>
          <div class="modal-body">
            <div class="row">
              <div class="col-12 col-sm-8">
                <label for="company-name" class="form-label">{{
                  fields?.companyName?.label
                }}</label>
                <Field
                  type="text"
                  v-model="company.Name"
                  class="form-control"
                  :class="{ 'border-danger': errors.companyName }"
                  id="company-name"
                  :placeholder="fields?.companyName?.placeholder"
                  aria-describedby="company-name"
                  autocomplete="off"
                  name="companyName"
                ></Field>
                <ErrorMessage name="companyName" class="error-message"></ErrorMessage>
              </div>
              <div class="col-12 col-sm-4 mt-3 mt-sm-0">
                <label for="Vat" class="form-label">{{ fields?.companyNumber?.label }}</label>
                <h5 class="inactive-control">{{ company.Vat }}</h5>
              </div>
            </div>
            <div class="row mt-3">
              <div class="col-12 col-sm-6">
                <label for="domain" class="form-label">{{ fields?.websiteUrl?.label }}</label>
                <Field
                  type="text"
                  v-model="company.Domain"
                  class="form-control"
                  :class="{ 'border-danger': errors.domain }"
                  id="domain"
                  :placeholder="fields?.websiteUrl?.placeholder"
                  aria-describedby="domain"
                  name="domain"
                ></Field>
                <ErrorMessage name="domain" class="error-message"></ErrorMessage>
              </div>
              <div class="col-12 col-sm-6 mt-3 mt-sm-0">
                <label class="form-label">{{ fields?.country?.label }}</label>
                <Field name="country" v-model="company.Country">
                  <multiselect
                    class="custom-multiselect"
                    :class="{ 'field-error': errors.country }"
                    v-model="company.Country"
                    :options="countries"
                    :placeholder="fields?.country?.placeholder"
                    selected-label=""
                    deselect-label=""
                    select-label=""
                    label="Name"
                    track-by="Id"
                    :loading="loaders.loaderMultiselectCountries"
                    @open="GetCountries()"
                  ></multiselect
                ></Field>
                <ErrorMessage name="country" class="error-message"></ErrorMessage>
              </div>
            </div>
            <div class="row mt-3">
              <div class="col-12 col-sm-6">
                <label class="form-label">{{ fields?.companySize?.label }}</label>
                <Field name="companySize" v-model="company.CompanySize">
                  <multiselect
                    class="custom-multiselect"
                    :class="{ 'field-error': errors.companySize }"
                    v-model="company.CompanySize"
                    :options="companySizes || []"
                    :placeholder="fields?.companySize?.placeholder"
                    selected-label=""
                    deselect-label=""
                    select-label=""
                    track-by="size"
                    label="textSize"
                  ></multiselect
                ></Field>
                <ErrorMessage name="companySize" class="error-message"></ErrorMessage>
              </div>
              <div class="col-12 col-sm-6 mt-3 mt-sm-0">
                <div class="d-flex align-items-center wrap mb-7-px">
                  <label class="form-label mb-0 me-2">{{ fields?.businessSectors?.label }}</label>
                  <RichTextComponent
                    :text="fields?.businessSectorNote?.textContent"
                  ></RichTextComponent>
                </div>

                <Field name="activitySectors" v-model="company.ActivitySectors">
                  <multiselect
                    class="custom-multiselect"
                    :class="{ 'field-error': errors.activitySectors }"
                    v-model="company.ActivitySectors"
                    :options="activitySectors"
                    :placeholder="fields?.businessSectors?.placeholder"
                    selected-label=""
                    deselect-label=""
                    select-label=""
                    label="Name"
                    track-by="Id"
                    :multiple="true"
                    :loading="loaders.loaderMultiselectActivitySectors"
                    @open="GetActivitySectors()"
                  ></multiselect
                ></Field>
                <ErrorMessage name="activitySectors" class="error-message"></ErrorMessage>
              </div>
            </div>

            <div class="col-12 mt-3">
              <label class="form-label">{{ fields?.selectCountriesWhereSale?.label }}</label>
              <Field name="deliveryCountries" v-model="company.DeliveryCountries">
                <multiselect
                  class="custom-multiselect"
                  :class="{ 'field-error': errors.deliveryCountries }"
                  v-model="company.DeliveryCountries"
                  :options="deliveryCountries"
                  :placeholder="fields?.selectCountriesWhereSale?.placeholder"
                  selected-label=""
                  deselect-label=""
                  select-label=""
                  :multiple="true"
                  label="Name"
                  track-by="Id"
                  :loading="loaders.loaderMultiselectDeliveryCountries"
                  @open="GetDeliveryCountries"
                ></multiselect
              ></Field>
              <ErrorMessage name="deliveryCountries" class="error-message"></ErrorMessage>
              <h6 class="color-grey fs-12px mt-2 ms-2">
                <i>{{ fields?.selectCountriesWhereSaleNote }}</i>
              </h6>
            </div>

            <div class="separator"></div>

            <div class="row mb-4">
              <div class="col-12 col-md mt-3 mt-lg-0">
                <label for="company-contact-person" class="form-label">{{
                  fields?.contactPerson.label
                }}</label>
                <h5 class="inactive-control">{{ company.ContactName }}</h5>
              </div>
              <div class="col-12 col-md mt-3 mt-lg-0">
                <label for="company-email" class="form-label">{{
                  fields?.contactEmail.label
                }}</label>
                <h5 class="inactive-control">{{ company.ContactEmail }}</h5>
              </div>
              <div class="col-12 col-md mt-3 mt-lg-0">
                <label for="company-contact-role" class="form-label">{{
                  fields?.role.label
                }}</label>
                <h5 class="inactive-control">{{ company.ContactPersonRole }}</h5>
              </div>
            </div>
          </div>
          <div class="modal-footer">
            <button type="sumbit" class="btn btn-primary">{{fields?.btnText}}</button>
          </div>
        </Form>
      </div>
    </div>
  </div>
</template>
<script>
import { Form, Field, ErrorMessage } from 'vee-validate'
import * as yup from 'yup'
import RichTextComponent from '../RichTextComponent.vue'
import { getOrganisationSizesQuery } from '@/graphs/companySizesGraph';
export default {
  name: 'EditCompanyModal',
  components: {
    Form,
    Field,
    ErrorMessage,
    RichTextComponent,
  },
  emits: ['updateOrganisation'],
  props: {
    copyCompany: {
      type: Object,
      default() {
        return {}
      },
    },
    fields: {},
  },
  data() {
    return {
      company: {
        Name: '',
        Vat: null,
        Domain: null,
        ActivitySectors: [],
        ContactName: '',
        ContactEmail: '',
        ContactPersonRole: null,
        CompanySize: null,
        Country: null,
        OrganisationSurveyId: null,
        DeliveryCountries: [],
        companySizes:[],
      },
      loaders: {},
      countries: [],
      companySizes: [],
      activitySectors: [],
      deliveryCountries: [],
    }
  },
  methods: {
    async GetOrganisationSizesSquidex() {
      const lang = this.$utils.getCookie()
      const query = getOrganisationSizesQuery(lang)
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.findOrganisationSizesSingleton
          //remove language
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          cleanData = this.$utils.transformImageFields(cleanData)
          this.companySizes = cleanData?.data?.sizes
          const obj = this.companySizes?.find((item) => item.size === this.company.CompanySize)
          this.company.CompanySize = obj || null
        })
        .catch((error) => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    ShowDomains() {
      $('#editCompanyModal').modal('hide')
      this.$router.push({
        name: 'domains',
      })
    },
    GetActivitySectors() {
      this.activitySectors = []
      this.loaders.loaderMultiselectActivitySectors = true
      this.$axios
        .get(`/api/Organisation/getActivitySectors`)
        .then((response) => {
          this.loaders.loaderMultiselectActivitySectors = false
          this.activitySectors = response.data
        })
        .catch(() => {
          this.loaders.loaderMultiselectActivitySectors = false
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    GetCountries() {
      this.countries = []
      this.loaders.loaderMultiselectCountries = true
      this.$axios
        .get(`/api/Organisation/getCountries`)
        .then((response) => {
          this.loaders.loaderMultiselectCountries = false
          this.countries = response.data
        })
        .catch(() => {
          this.loaders.loaderMultiselectCountries = false
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    GetDeliveryCountries() {
      this.deliveryCountries = []
      this.loaders.loaderMultiselectDeliveryCountries = true
      this.$axios
        .get(`/api/Organisation/getDeliveryCountries`)
        .then((response) => {
          this.loaders.loaderMultiselectDeliveryCountries = false
          this.deliveryCountries = response.data
        })
        .catch(() => {
          this.loaders.loaderMultiselectDeliveryCountries = false
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    EditCompany() {
      this.$store.commit('SET_LOADER', true)
      const obj = {
        Id: this.company.Id,
        Name: this.company.Name,
        Domain: this.company.Domain,
        ActivitySectors: this.company.ActivitySectors.map((item) => item.Id),
        CompanySize: this.company.CompanySize?.size,
        CountryId: this.company.Country.Id,
        DeliveryCountries: this.company.DeliveryCountries.map((item) => item.Id),
      }
      this.$axios
        .put(`/api/Organisation/updateOrganisation`, obj)
        .then((response) => {
          this.$emit('updateOrganisation')
          $('#editCompanyModal').modal('hide')
          this.$store.commit('SET_LOADER', false)
          this.$utils.ToastNotify('success', this.fields?.confirmMessage)
        })
        .catch(() => {
          this.$store.commit('SET_LOADER', false)
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
  },
  watch: {
    copyCompany(newVal, oldVal) {
      this.company = JSON.parse(JSON.stringify(newVal))
      this.GetOrganisationSizesSquidex()
    },
  },
  computed: {
    schema() {
      return yup.object({
        companyName: yup
          .string()
          .required(this.fields?.validations?.companyName?.requiredField)
          .min(3, this.fields?.validations?.companyName?.minValueRequired)
          .max(500, this.fields?.validations?.companyName?.maxValueRequired),
        domain: yup
          .string()
          .nullable()
          .trim()
          .transform((currentValue) => {
            if (!currentValue) return ''

            const doesNotStartWithHttp = !(
              currentValue.startsWith('http://') || currentValue.startsWith('https://')
            )

            if (doesNotStartWithHttp) {
              return `http://${currentValue}`
            }
            return currentValue
          })
          .required(this.fields?.validations?.websiteUrl?.requiredField)
          .url(this.fields?.validations?.websiteUrl?.invalidUrl),
        country: yup.object().required(this.fields?.validations?.country?.requiredField),
        companySize: yup
          .object()
          .required(this.fields?.validations?.companySize?.requiredField),
        activitySectors: yup
          .array()
          .min(1, this.fields?.validations?.businessSectors?.selectAtLeastOneElement)
          .required(this.fields?.validations?.businessSectors?.requiredField),
        deliveryCountries: yup
          .array()
          .min(1, this.fields?.validations?.countriesWhereSale?.selectCountry)
          .required(this.fields?.validations?.countriesWhereSale?.selectCountry),
      })
    },
  },
}
</script>
<style scoped>
.separator {
  height: 1px;
  width: 100%;
  background-color: var(--neutral-200);
  margin: 24px 0px;
}

.modal-dialog {
  max-width: 1000px;
}
.modal-content {
  border: none;
  padding: 24px;
  border-radius: 12px;
}
.modal-header {
  padding: 0px;
  border-bottom: 0px;
}
.modal-body {
  padding: 0px;
}

.modal-title {
  font-size: 32px;
  color: var(--neutral-900);
  font-weight: 600 !important;
  text-align: center;
  font-family: 'Roboto Condensed';
}
h5 {
  color: var(--neutral-900);
  font-size: 15px;
}
h6 {
  color: var(--neutral-700);
  font-size: 12px;
}

.btn {
  width: 206px;
}
</style>
