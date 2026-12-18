<template>
  <div class="container-lg p-se-20-px">
    <div class="contact-us">
      <Form
        @submit="SendMessage"
        ref="formContactUs"
        :validation-schema="schema"
        v-slot="{ errors }"
      >
        <div class="row">
          <div v-if="dataSquidex?.title" class="col-12 col-lg-5 col-xl-6 paddings px-5 px-lg-auto d-flex flex-column justify-content-center">
            <h1 class="title">{{ dataSquidex?.title }}</h1>
            <div>
              <label for="contact-us-name" class="form-label">{{ dataSquidex?.name?.label }}</label>
              <Field
                type="text"
                v-model="message.Name"
                class="form-control"
                :class="{ 'border-danger': errors.name }"
                id="contact-us-name"
                :placeholder="dataSquidex?.name?.placeholder"
                aria-describedby="contact-us-name"
                name="name"
              ></Field>
              <ErrorMessage name="name" class="error-message"></ErrorMessage>
            </div>
            <div class="mt-3">
              <label for="contact-us-email" class="form-label">{{
                dataSquidex?.email?.label
              }}</label>
              <Field
                type="email"
                v-model="message.Email"
                class="form-control"
                :class="{ 'border-danger': errors.email }"
                id="contact-us-email"
                :placeholder="dataSquidex?.email?.placeholder"
                aria-describedby="email"
                name="email"
              ></Field>
              <ErrorMessage name="email" class="error-message"></ErrorMessage>
            </div>
            <div class="mt-3">
              <label for="contact-us-message" class="form-label">{{
                dataSquidex?.message?.label
              }}</label>
              <Field
                as="textarea"
                rows="3"
                v-model="message.Message"
                class="form-control"
                :class="{ 'border-danger': errors.message }"
                id="contact-us-message"
                :placeholder="dataSquidex?.message?.placeholder"
                aria-describedby="message"
                name="message"
              ></Field>
              <ErrorMessage name="message" class="error-message"></ErrorMessage>
            </div>

            <button class="btn btn-secondary mt-4" type="submit">{{ dataSquidex?.btnText }}</button>
          </div>
          <div class="col-12 col-lg-5 col-xl-6 paddings px-5 px-lg-auto" v-else>
            <LoaderContactComponent></LoaderContactComponent>
          </div>

          <div class="col-12 col-lg-7 col-xl-6 bg-blue">
            <img class="figure-1" src="@/assets/images/contact-us-figure-1.png" alt="" />
            <img class="figure-2" src="@/assets/images/contact-us-figure-2.png" alt="" />
            <div class="get-in-touch">
              <div v-if="dataSquidex?.getInTouch">
                <h2 class="color-white fw-600 roboto-cond mb-40-px">
                  {{ dataSquidex?.getInTouch }}
                </h2>

                <a
                  v-for="(item, index) in dataSquidex?.socialMediaItems"
                  class="source"
                  rel="noopener noreferrer"
                  :href="item.link"
                  ><img :src="item.iconImage" alt="email" />
                  <h4>{{ item.name }}</h4></a
                >
              </div>
              <LoaderContactGetInTouchComponent v-else></LoaderContactGetInTouchComponent>
            </div>
          </div>
        </div>
      </Form>
    </div>
  </div>
</template>
<script>
import RichTextComponent from '@/components/RichTextComponent.vue'
import { getContactQuery } from '@/graphs/contactGraph'
import { Form, Field, ErrorMessage } from 'vee-validate'
import LoaderContactComponent from '../loaders/LoaderContactComponent.vue'
import LoaderContactGetInTouchComponent from '../loaders/LoaderContactGetInTouchComponent.vue'
import * as yup from 'yup'
export default {
  name: '',
  components: {
    Form,
    Field,
    ErrorMessage,
    RichTextComponent,
    LoaderContactComponent,
    LoaderContactGetInTouchComponent,
  },
  data() {
    return {
      message: {
        Name: '',
        Email: '',
        Message: '',
        CaptchaToken: null,
      },
      dataSquidex: null,
      loaders: {},
    }
  },
  methods: {
    async GetContactDataSquidex() {
      const lang = this.$utils.getCookie()

      const query = getContactQuery(lang)
      this.loaders.isSquidexDataLoaded = false
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.queryContactUsContents[0]?.data
          //remove language
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          cleanData = this.$utils.transformImageFields(cleanData)
          this.dataSquidex = cleanData
          this.loaders.isSquidexDataLoaded = true
        })
        .catch((error) => {
          this.loaders.isSquidexDataLoaded = true
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    async SendMessage() {
      this.$store.commit('SET_LOADER', true)
      await new Promise((resolve) => grecaptcha.ready(resolve))
      const token = await grecaptcha.execute(import.meta.env.VITE_GOOGLE_RECAPCHA_PUBLIC, {
        action: 'constactUs',
      })
      this.message.CaptchaToken = token
      this.$axios
        .post(`/api/Organisation/contactUs`, this.message)
        .then((response) => {
          this.$store.commit('SET_LOADER', false)
          this.$utils.ToastNotify('success', this.dataSquidex?.confirmSendMessage)
          this.$refs.formContactUs.resetForm()
        })
        .catch((error) => {
          this.$store.commit('SET_LOADER', false)
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
  },
  computed: {
    schema() {
      if (!this.dataSquidex) return yup.object({})

      return yup.object({
        name: yup
          .string()
          .required(this.dataSquidex?.validations?.name?.requiredField)
          .min(3, this.dataSquidex?.validations?.name?.minValueRequired)
          .max(500, this.dataSquidex?.validations?.name?.maxValueRequired),
        email: yup
          .string()
          .required(this.dataSquidex?.validations?.email?.requiredField)
          .email(this.dataSquidex?.validations?.email?.invalidEmailAddress)
          .min(3, this.dataSquidex?.validations?.email?.minValueRequired)
          .max(100, this.dataSquidex?.validations?.email?.maxValueRequired),
        message: yup
          .string()
          .required(this.dataSquidex?.validations?.message?.requiredField)
          .min(3, this.dataSquidex?.validations?.message?.minValueRequired)
          .max(1000, this.dataSquidex?.validations?.email?.maxValueRequired),
      })
    },
  },

  mounted() {
    this.$loadRecaptchaScript()
  },
  created() {
    this.GetContactDataSquidex()
  },
}
</script>
<style scoped>
.contact-us {
  margin-top: 95px;
  background-color: #ffffff;
  border-radius: 24px;
  box-shadow: 0px 12px 64px 0px #64879e29;
  overflow: hidden;
}

.title {
  font-family: 'Roboto Condensed';
  font-size: 36px;
  font-weight: 600 !important;
  color: var(--neutral-900);
  margin-bottom: 35px;
}

.bg-blue {
  background-image: url('@/assets/images/bg-contact-responsive.webp');
  position: relative;
  display: flex;
  align-items: center;
  justify-content: center;
  background-repeat: no-repeat;
  background-size: cover;
  min-height: 600px;
}

.paddings {
  padding: 40px 0px 40px 40px;
}

.figure-1 {
  display: none;
}
.figure-2 {
  position: absolute;
  bottom: 0px;
  right: 0px;
}

.get-in-touch {
  display: flex;
  flex-direction: column;
}
.get-in-touch .source {
  display: flex;
  align-items: center;
  gap: 8px;
  color: #ffffff;
  margin-bottom: 10px;
}
.source a {
  color: #ffffff;
}

.source h4 {
  text-transform: uppercase;
}
.source a:hover {
  color: #dddddd;
}

@media (min-width: 768px) {
  .contact-us {
    margin-top: 120px;
  }
}

@media (min-width: 992px) {
  .bg-blue {
    background-image: url('@/assets/images/bg-contact.webp');
    position: relative;
    display: flex;
    align-items: center;
    justify-content: center;
    background-repeat: no-repeat;
    background-size: cover;
  }
  .figure-1 {
    display: block;
    position: absolute;
    top: 0px;
    right: 0px;
  }
}
@media (min-width: 1200px) {
  .title {
    font-size: 48px;
    margin-bottom: 56px;
  }
}
</style>
