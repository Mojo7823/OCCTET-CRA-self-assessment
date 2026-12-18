<template>
  <div
    class="modal fade"
    id="surveyModal"
    tabindex="-1"
    aria-labelledby="exampleModalLabel"
    aria-hidden="true"
  >
    <div class="modal-dialog modal-dialog-centered">
      <div class="modal-content">
        <div class="modal-header">
          <h5 data-v-49f3ed6b="" class="modal-title" id="exampleModalLabel">{{ survey.Title }}</h5>
          <button
            type="button"
            class="btn-close"
            data-bs-dismiss="modal"
            aria-label="Close"
          ></button>
        </div>
        <!-- {{ survey }} -->
        <div class="modal-body">
          <div class="container-survey" ref="containerSurvey">
            <div
              :id="`section-survey-${indexSection + 1}`"
              v-for="(section, indexSection) in survey.Sections"
            >
              <div class="collapse show" :id="`collapse${section.Id}`">
                <div class="ps-3 border-start">
                  <div
                    v-for="(question, indexSectionQuestion) in section.Questions"
                    :key="question.Id"
                  >
                    <div v-if="question.Type === 'Text'">
                      <Text
                        @AIgenerate="SendQuestionToOxy(question)"
                        :modelValue="question"
                        @update:modelValue="question = $event"
                        :index="indexSectionQuestion + 1"
                        :disabledField="survey.Submited"
                        :placeholder="dataSquidex?.textComponentPlaceholder"
                        :organisationSurveyIdProp="surveyId"
                      />

                      <div :id="`validation-id-${question.Id}`">
                        <ValidationComponent
                          :answer="question.Answer"
                          :submitted="isFormSubmitted"
                          :text="dataSquidex?.validation"
                        ></ValidationComponent>
                      </div>
                    </div>
                    <div v-if="question.Type === 'Single choice'">
                      <Check
                        @AIgenerate="SendQuestionToOxy(question)"
                        :modelValue="question"
                        @update:modelValue="question = $event"
                        @updateSurvey="UpdateSurveyAfterAnswer()"
                        :other="dataSquidex?.check"
                        :index="indexSectionQuestion + 1"
                        :disabledField="survey.Submited"
                        :organisationSurveyIdProp="surveyId"
                      />
                      <div :id="`validation-id-${question.Id}`">
                        <ValidationComponent
                          :answer="question.Answer"
                          :submitted="isFormSubmitted"
                          :text="dataSquidex?.validation"
                        ></ValidationComponent>
                      </div>
                    </div>
                    <div v-if="question.Type === 'Multiple choice'">
                      <CheckMultiple
                        @AIgenerate="SendQuestionToOxy(question)"
                        :modelValue="question"
                        @update:modelValue="question = $event"
                        @updateSurvey="UpdateSurveyAfterAnswer()"
                        :other="dataSquidex?.check"
                        :index="indexSectionQuestion + 1"
                        :disabledField="survey.Submited"
                        :organisationSurveyIdProp="surveyId"
                      />
                      <div :id="`validation-id-${question.Id}`">
                        <ValidationComponent
                          :answer="question.Answer"
                          :submitted="isFormSubmitted"
                          :text="dataSquidex?.validation"
                        ></ValidationComponent>
                      </div>
                    </div>

                    <template v-if="question.SubSections && question.SubSections.length">
                      <div class="ms-lg-5">
                        <template v-for="(subsection, indexSub) in question.SubSections">
                          <button
                            class="btn-expand"
                            type="button"
                            data-bs-toggle="collapse"
                            :data-bs-target="`#collapse${section.Id}-${subsection.Id}`"
                            aria-expanded="false"
                            aria-controls="collapseExample"
                          >
                            <h4 class="fw-600 mb-3 color-N-900">
                              <i>{{ subsection.Title }}</i>
                            </h4>
                            <img
                              class="arrow-collapse"
                              src="@/assets/images/collapse-up.svg"
                              alt=""
                            />
                          </button>

                          <div class="collapse show" :id="`collapse${section.Id}-${subsection.Id}`">
                            <div class="ps-3 border-start">
                              <div
                                v-for="(subQuestion, indexSubQuestion) in subsection.Questions"
                                :key="indexSubQuestion"
                              >
                                <div v-if="subQuestion.Type === 'Text'">
                                  <Text
                                    @AIgenerate="SendQuestionToOxy(subQuestion)"
                                    :modelValue="subQuestion"
                                    @update:modelValue="subQuestion = $event"
                                    :index="indexSub + 1"
                                    :disabledField="survey.Submited"
                                    :placeholder="dataSquidex?.textComponentPlaceholder"
                                    :organisationSurveyIdProp="surveyId"
                                  />
                                  <div :id="`validation-id-${subQuestion.Id}`">
                                    <ValidationComponent
                                      :answer="subQuestion.Answer"
                                      :submitted="isFormSubmitted"
                                      :text="dataSquidex?.validation"
                                    ></ValidationComponent>
                                  </div>
                                </div>
                                <div v-if="subQuestion.Type === 'Single choice'">
                                  <Check
                                    @AIgenerate="SendQuestionToOxy(subQuestion)"
                                    :modelValue="subQuestion"
                                    @update:modelValue="subQuestion = $event"
                                    @updateSurvey="UpdateSurveyAfterAnswer()"
                                    :index="indexSubQuestion + 1"
                                    :disabledField="survey.Submited"
                                    :organisationSurveyIdProp="surveyId"
                                  />
                                  <div :id="`validation-id-${subQuestion.Id}`">
                                    <ValidationComponent
                                      :answer="subQuestion.Answer"
                                      :submitted="isFormSubmitted"
                                      :text="dataSquidex?.validation"
                                    ></ValidationComponent>
                                  </div>
                                </div>
                                <div v-if="subQuestion.Type === 'Multiple choice'">
                                  <CheckMultiple
                                    @AIgenerate="SendQuestionToOxy(subQuestion)"
                                    :modelValue="subQuestion"
                                    @update:modelValue="subQuestion = $event"
                                    @updateSurvey="UpdateSurveyAfterAnswer()"
                                    :index="indexSubQuestion + 1"
                                    :disabledField="survey.Submited"
                                    :organisationSurveyIdProp="surveyId"
                                  />
                                  <div :id="`validation-id-${question.Id}`">
                                    <ValidationComponent
                                      :answer="subQuestion.Answer"
                                      :submitted="isFormSubmitted"
                                      :text="dataSquidex?.validation"
                                    ></ValidationComponent>
                                  </div>
                                </div>
                              </div>
                            </div>
                          </div>
                        </template>
                      </div>
                    </template>
                  </div>
                  <template v-if="section.SubSections">
                    <div class="ms-lg-5">
                      <template v-for="(subs, indexSubSection) in section.SubSections">
                        <button
                          class="btn-expand"
                          type="button"
                          data-bs-toggle="collapse"
                          :data-bs-target="`#collapse${section.Id}-${subs.Id}`"
                          aria-expanded="false"
                          aria-controls="collapseExample"
                        >
                          <h4 class="fw-600 mb-3 color-N-900">
                            <i>{{ subs.Title }}</i>
                          </h4>
                          <img
                            width="20"
                            class="arrow-collapse"
                            src="@/assets/images/collapse-up.svg"
                            alt=""
                          />
                        </button>
                        <div class="collapse show" :id="`collapse${section.Id}-${subs.Id}`">
                          <div class="border-start ps-3">
                            <div v-for="(question, indexQuestion) in subs.Questions">
                              <div v-if="question.Type === 'Text'">
                                <Text
                                  @AIgenerate="SendQuestionToOxy(question)"
                                  :modelValue="question"
                                  @update:modelValue="question = $event"
                                  :index="indexQuestion + 1"
                                  :disabledField="survey.Submited"
                                  :placeholder="dataSquidex?.textComponentPlaceholder"
                                  :organisationSurveyIdProp="surveyId"
                                />
                                <div :id="`validation-id-${question.Id}`">
                                  <ValidationComponent
                                    :answer="question.Answer"
                                    :submitted="isFormSubmitted"
                                    :text="dataSquidex?.validation"
                                  ></ValidationComponent>
                                </div>
                              </div>
                              <div v-if="question.Type === 'Single choice'">
                                <Check
                                  @AIgenerate="SendQuestionToOxy(question)"
                                  :modelValue="question"
                                  @update:modelValue="question = $event"
                                  @updateSurvey="UpdateSurveyAfterAnswer()"
                                  :index="indexQuestion + 1"
                                  :disabledField="survey.Submited"
                                  :organisationSurveyIdProp="surveyId"
                                />
                                <div :id="`validation-id-${question.Id}`">
                                  <ValidationComponent
                                    :answer="question.Answer"
                                    :submitted="isFormSubmitted"
                                    :text="dataSquidex?.validation"
                                  ></ValidationComponent>
                                </div>
                              </div>
                              <div v-if="question.Type === 'Multiple choice'">
                                <CheckMultiple
                                  @AIgenerate="SendQuestionToOxy(question)"
                                  :modelValue="question"
                                  @update:modelValue="question = $event"
                                  @updateSurvey="UpdateSurveyAfterAnswer()"
                                  :index="indexQuestion + 1"
                                  :disabledField="survey.Submited"
                                  :organisationSurveyIdProp="surveyId"
                                />
                                <div :id="`validation-id-${question.Id}`">
                                  <ValidationComponent
                                    :answer="question.Answer"
                                    :submitted="isFormSubmitted"
                                    :text="dataSquidex?.validation"
                                  ></ValidationComponent>
                                </div>
                              </div>
                            </div>
                          </div>
                        </div>
                      </template>
                    </div>
                  </template>
                </div>
              </div>
            </div>
          </div>
        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
          <button
            type="button"
            class="btn btn-primary"
            @click="survey?.Submited ? RetakeSurvey() : SubmitSurvey()"
          >
            {{
              survey?.Submited
                ? dataSquidex?.textRetakeDataCollectionSurvey
                : dataSquidex?.submitBtn
            }}
          </button>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { Form, Field, ErrorMessage } from 'vee-validate'
import Check from '../Others/Survey/Check.vue'
import CheckMultiple from '../Others/Survey/CheckMultiple.vue'
import Text from '../Others/Survey/Text.vue'
import ValidationComponent from '../Others/Survey/ValidationComponent.vue'
import * as yup from 'yup'
import NoContentSurveys from '../noDataState/NoContentSurveys.vue'
import { getSurveyPageQuery } from '@/graphs/surveyPageGraph'
export default {
  name: 'SurveyModal',
  components: {
    Form,
    Field,
    ErrorMessage,
    Check,
    CheckMultiple,
    Text,
    ValidationComponent,
    NoContentSurveys,
  },
  emits: ['updateOrganisation', 'getSurveys', 'retakeSurvey'],
  props: {
    surveyId: null,
  },
  data() {
    return {
      dataSquidex: null,
      survey: {},
      isFormSubmitted: false,
    }
  },
  methods: {
    ScrollToTopModal() {
      const el = this.$refs.containerSurvey
      if (el) {
        el.scrollTo({
          top: -9999,
          behavior: 'smooth',
        })
      }
    },
    RetakeSurvey() {
      this.$emit('retakeSurvey')
      this.ScrollToTopModal()
    },
    async SubmitSurvey() {
      if (!this.survey.Submited) {
        this.isFormSubmitted = true
        const isFormValid = this.ValidateAllSections(this.survey.Sections)
        if (isFormValid) {
          const searchParams = {
            OrganisationSurveyId: this.surveyId,
          }
          this.$store.commit('SET_LOADER', true)
          this.$axios
            .post(`/api/Survey/submitSurvey?${new URLSearchParams(searchParams)}`)
            .then((response) => {
              this.$store.commit('SET_LOADER', false)

              $('#surveyModal').modal('hide')
              this.$utils.ToastNotify('success', this.dataSquidex?.surveySubmittedMsg)
              this.$emit('getSurveys')
            })
            .catch(() => {
              this.$store.commit('SET_LOADER', false)
              this.$utils.ToastNotifySomethingWentWrong()
            })
        }
      }
    },
    ValidateAllSections(sections) {
      for (const section of sections) {
        if (!this.ValidateSection(section)) {
          return false
        }
      }
      return true
    },
    ValidateSection(section) {
      for (const question of section.Questions) {
        if (!question.Answer || question.Answer === '') {
          this.ScrollToValidation(question.Id)
          return false
        }
        if (question.Type == 'Single choice') {
          if (
            question.Answer?.Answer == this.dataSquidex?.check?.otherAnswer &&
            !question.Answer.Mentions
          ) {
            this.ScrollToValidation(question.Id)
            return false
          }
        }

        if (question.SubSections && question.SubSections.length > 0) {
          for (const sub of question.SubSections) {
            for (const subQuestion of sub.Questions) {
              if (!subQuestion.Answer || subQuestion.Answer === '') {
                this.ScrollToValidation(subQuestion.Id)
                return false
              }
              if (subQuestion.Type == 'Single choice') {
                if (
                  subQuestion.Answer?.Answer == this.dataSquidex?.check?.otherAnswer &&
                  !subQuestion.Answer.Mentions
                ) {
                  this.ScrollToValidation(subQuestion.Id)
                  return false
                }
              }
            }
          }
        }
      }
      if (section.SubSections) {
        for (const subs of section.SubSections) {
          for (const question of subs.Questions) {
            if (!question.Answer || question.Answer === '') {
              this.ScrollToValidation(question.Id)
              return false
            }
            if (question.Type == 'Single choice') {
              if (
                question.Answer?.Answer == this.dataSquidex?.check?.otherAnswer &&
                !question.Answer.Mentions
              ) {
                this.ScrollToValidation(question.Id)
                return false
              }
            }
          }
        }
      }
      return true
    },
    ScrollToValidation(idValidation) {
      const idValidationComponent = `validation-id-` + idValidation
      const element = document.getElementById(idValidationComponent)
      if (element) {
        const rect = element.getBoundingClientRect()
        const offset = rect.top + window.pageYOffset
        const centerY = offset - window.innerHeight / 2 + element.offsetHeight / 2
        window.scrollTo({
          top: centerY,
          behavior: 'smooth',
        })
      }
    },
    async GetHomeDataSquidex() {
      const lang = this.$utils.getCookie()

      const query = getSurveyPageQuery(lang)
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.findSurveyPageSingleton?.data
          //remove language
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          this.dataSquidex = cleanData
        })
        .catch((error) => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    async GetSurvey(id) {
      const searchParams = {
        OrganizationSurveyId: id,
      }
      await this.$axios
        .get(`/api/Survey/getOrganizationSurvey?${new URLSearchParams(searchParams)}`)
        .then((response) => {
          if (response.data.Type) {
            this.PrepareSurvey(response)
          }
        })
        .catch((error) => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    PrepareSurvey(response) {
      this.survey = response.data
      //process QUESTIONS from sections level 1
      this.survey.Sections = this.survey.Sections.map((section) => ({
        ...section,
        Questions: section.Questions.map((question) => ({
          ...question,
          Answer:
            question.Type === 'Single choice' || question.Type === 'Multiple choice'
              ? (question.Answers?.find((item) => item.Check) ?? null)
              : question.Answer,
        })),
      }))
      //process SUBSECTIONS level 1 which have parent id & questions from them,
      this.survey.Sections = this.survey.Sections.map((section) => {
        return {
          ...section,
          SubSections: section.SubSections.filter((subs) => subs.ParentId).map((subs) => ({
            ...subs,
            Questions: subs.Questions.map((question) => ({
              ...question,
              Answer:
                question.Type === 'Single choice' || question.Type === 'Multiple choice'
                  ? (question.Answers?.find((item) => item.Check) ?? null)
                  : question.Answer,
            })),
          })),
        }
      })
      this.survey.Sections = this.survey.Sections.map((section) => {
        //add Subsections field for each question
        const updatedQuestions = section.Questions.map((question) => ({
          ...question,
          SubSections: [],
        }))
        const subsections = section.SubSections
        //for each SUBSECTION find index of it which have parentId == id of question(from questions list), and add it to Subsections of it
        if (subsections.length) {
          subsections.forEach((subsec) => {
            const questionIndex = updatedQuestions.findIndex((q) => q.Id === subsec.ParentId)
            if (questionIndex !== -1) updatedQuestions[questionIndex].SubSections.push(subsec)
          })
        }
        return {
          ...section,
          Questions: updatedQuestions,
        }
      })
    },
    UpdateSurveyAfterAnswer() {
      const searchParams = {
        OrganizationSurveyId: this.surveyId,
      }
      this.$axios
        .get(`/api/Survey/getOrganizationSurvey?${new URLSearchParams(searchParams)}`)
        .then((response) => {
          this.PrepareSurvey(response)
        })
        .catch((error) => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    HandleCloseModal() {
      let modal = document.getElementById('surveyModal')
      if (modal) {
        let app = this
        app.$emit('getSurveys')
        modal.addEventListener('hide.bs.modal', function () {
          app.isFormSubmitted = false
          app.ScrollToTopModal()
          app.$emit('getSurveys')
        })
        modal.addEventListener('hidden.bs.modal', function () {
          app.ScrollToTopModal()
        })
      }
    },
  },
  watch: {
    surveyId(newVal, oldVal) {
      this.GetSurvey(newVal)
    },
  },
  computed: {
    schema() {
      return yup.object({})
    },
  },
  async created() {
    this.GetHomeDataSquidex()
  },
  mounted() {
    this.HandleCloseModal()
  },
}
</script>
<style scoped>
.modal-dialog {
  max-width: 1000px;
}

.container-survey {
  min-height: 600px;
  max-height: 600px;
  overflow-y: auto;
  padding-top: 1px;
}
</style>
