<template>
  <div class="blue-bg">
    <div class="container-text m-auto">
      <RichTextComponent
        class="pt-80-px"
        :text="dataSquidex?.title?.textContent"
      ></RichTextComponent>

      <div class="custom dropdown mt-40-px mx-3 mx-xl-0" ref="dropdownInputAi">
        <input
          data-bs-toggle="dropdown"
          aria-expanded="false"
          :placeholder="dataSquidex?.dropdownQuestions?.placeholder"
          v-model="filter.SearchText"
          @keydown.enter="SendQuestionToOxy()"
          type="text"
        />
        <img class="search" src="@/assets/images/dropdown-search-lupe.svg" alt="" />
        <img
          @click="ToggleDropdown()"
          class="arrow"
          src="@/assets/images/dropdown-search-arrow.svg"
          alt=""
        />

        <ul
          class="dropdown-menu"
          aria-labelledby="dropdownMenuButton1"
          role="menu"
          v-for="section in dataSquidex?.dropdownQuestions?.itemsDropdown"
        >
          <h6 class="dropdown-category">{{ section.title }}</h6>
          <div
            @click="OpenModalSeeQuestion(option?.data?.answer?.textContent, option?.data?.question)"
            class="question"
            v-for="option in section?.items"
            :key="option"
          >
            <div>
              <img src="@/assets/images/dropdown-star.svg" alt="" />
              {{ option?.data?.question }}
            </div>
            <img src="@/assets/images/dropdown-arrow.svg" alt="" />
          </div>
          <hr />
        </ul>
      </div>
    </div>
    <div class="container-lg px-3">
      <div class="white-box position-relative px-4 px-md-5">
        <img
          class="blue-form-desktop d-none d-md-block"
          src="@/assets/images/surveys-blue-form.png"
          alt=""
        />
        <!-- <img class="blue-form-mobile" src="@/assets/images/blue-form-mobile.png" alt="" /> -->
        <div class="row w-100 mx-0">
          <div
            class="col-12 col-md-4 z-index-1 d-flex flex-column align-items-center align-items-md-start justify-content-between mb-4 mb-md-0"
          >
            <div class="text-center text-md-start">
              <h3>{{ dataSquidex?.card?.title }}</h3>
              <RichTextComponent
                class="mt-2"
                :text="dataSquidex?.card?.text?.textContent"
              ></RichTextComponent>
            </div>

            <router-link
              :to="{ name: 'craDetails' }"
              class="btn btn-info btn-md fit-content mx-auto mx-md-0"
              >{{ dataSquidex?.card?.btn?.plainText }}</router-link
            >
          </div>
          <div class="col-12 col-md-4 text-center position-relative">
            <img class="girl-image" src="@/assets/images/surveys-girl-image.svg" alt="" />
          </div>
          <div
            class="col-12 col-md-4 z-index-1 d-flex flex-column align-items-center align-items-md-end justify-content-between mt-4 mt-md-0"
          >
            <div class="d-flex flex-column align-items-center align-items-md-end">
              <h3>{{ surveyDetails?.Name }}</h3>
              <!-- {{ surveyDetails }} -->
              <h4 class="mt-2 text-truncate-2" :title="surveyDetails?.Description">
                {{ surveyDetails?.Description }}
              </h4>
            </div>

            <button
              type="button"
              @click="OpenModalSurvey(surveyDetails?.SurveyVersionId)"
              class="btn btn-primary btn-md mt-4 fit-content"
            >
              {{ btnTextDataCollectionDataSurvey }}
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>

  <div class="container-lg mt-5" v-if="hasNewVersion">
    <div class="card-blue w-100 d-flex align-items-center mt-4">
      <img src="@/assets/images/corner-right-card-blue.png" class="corner-right" alt="" />
      <img src="@/assets/images/corner-left-card-blue.png" class="corner-left" alt="" />

      <div class="gap-3 align-items-center row">
        <div class="col-auto d-none d-sm-block">
          <img src="@/assets/images/robot-small.png" class="w-auto" alt="" />
        </div>
        <div class="col">
          <div v-if="dataSquidex?.newSurveyVersionAvailable?.textContent">
            <RichTextComponent
              :text="dataSquidex?.newSurveyVersionAvailable?.textContent"
            ></RichTextComponent>
          </div>
        </div>
      </div>
    </div>
  </div>

  <div v-for="(survey, index) in mainSurveys">
    <div v-if="index % 2 === 0" class="container-lg mt-4 p-se-20-px">
      <div class="row flex">
        <div class="col-12 col-xl-6 ps-xl-5">
          <StepsComponent
            :activeStep="index + 1"
            :total="surveys.Count - 1"
            :stepName="dataSquidex.stepWord"
          ></StepsComponent>
          <h1 class="title">{{ survey.Name }}</h1>
          <h4>
            <p>
              {{ survey.Description }}
            </p>
          </h4>
        </div>

        <div
          class="col-12 col-xl-6 d-flex justify-content-center align-items-md-center h-100 mt-5 mt-xl-0 col-min-height"
        >
          <div class="position-relative w-100">
            <img class="img-section" :src="$utils.ShowDynamicImage(survey?.Image)" alt="" />

            <div class="absolute-btns">
              <div class="row">
                <div class="col-6 d-flex flex-column justify-content-end">
                  <div v-if="survey?.NumberOfFinishedSurveys > 0">
                    <h6 class="fw-600 mb-12-px color-N-700">
                      {{ survey?.NumberOfFinishedSurveys }}
                      {{ dataSquidex?.buttonsSurveys?.seeHistoryLabel }}
                    </h6>
                    <router-link
                      :to="{
                        name: 'surveys-by-category',
                        params: {
                          surveyId: survey?.Id,
                          categorySurvey: survey?.Name,
                        },
                      }"
                      class="btn btn-secondary btn-md w-100"
                      type="button"
                      >{{ dataSquidex?.buttonsSurveys?.seeHistoryBtn }}</router-link
                    >
                  </div>
                </div>
                <div class="col-6 d-flex flex-column justify-content-end h-100 mt-3">
                  <h6
                    class="fw-600 mb-12-px color-N-700"
                    v-if="
                      (survey?.NewVersion && survey?.ProgressedSurveyId) ||
                      (survey?.NewVersion && !survey?.ProgressedSurveyId)
                    "
                  >
                    {{ dataSquidex?.buttonsSurveys?.startNewVersionLabel }}
                  </h6>
                  <h6 class="fw-600 mb-12-px color-N-700" v-else>
                    {{
                      survey?.ProgressedSurveyId
                        ? dataSquidex?.buttonsSurveys?.continueLabel
                        : dataSquidex?.buttonsSurveys?.startLabel
                    }}
                  </h6>

                  <router-link
                    v-if="survey?.ProgressedSurveyId && !survey?.NewVersion"
                    :to="{
                      name: 'survey',
                      params: {
                        surveyId: survey?.ProgressedSurveyId,
                        surveyName: survey?.Name,
                        categorySurveyId: survey?.Id,
                      },
                    }"
                    class="btn btn-primary btn-md w-100"
                    type="button"
                  >
                    {{ dataSquidex?.buttonsSurveys?.continueBtn }}
                  </router-link>
                  <button
                    v-else
                    @click="StartSurvey(survey?.SurveyVersionId, survey?.Name, survey?.Id)"
                    class="btn btn-primary btn-md w-100"
                    type="button"
                  >
                    {{ dataSquidex?.buttonsSurveys?.startBtn }}
                  </button>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
      <hr />
    </div>

    <div v-else class="container-lg mt-4 p-se-20-px">
      <div class="row flex">
        <div
          class="col-12 col-xl-6 d-flex justify-content-center align-items-md-center h-100 mt-5 mt-xl-0 col-min-height order-last order-xl-first"
        >
          <div class="position-relative w-100">
            <img class="img-section" :src="$utils.ShowDynamicImage(survey?.Image)" alt="" />

            <div class="absolute-btns">
              <div class="row">
                <div class="col-6 d-flex flex-column justify-content-end h-100 mt-3">
                  <div v-if="survey?.NumberOfFinishedSurveys > 0">
                    <h6 class="fw-600 mb-12-px color-N-700">
                      {{ survey?.NumberOfFinishedSurveys }}
                      {{ dataSquidex?.buttonsSurveys?.seeHistoryLabel }}
                    </h6>
                    <router-link
                      :to="{
                        name: 'surveys-by-category',
                        params: {
                          surveyId: survey?.Id,
                          categorySurvey: survey?.Name,
                        },
                      }"
                      class="btn btn-secondary btn-md w-100"
                      type="button"
                      >{{ dataSquidex?.buttonsSurveys?.seeHistoryBtn }}</router-link
                    >
                  </div>
                </div>
                <div class="col-6 d-flex flex-column justify-content-end h-100 mt-3">
                  <h6
                    class="fw-600 mb-12-px color-N-700"
                    v-if="
                      (survey?.NewVersion && survey?.ProgressedSurveyId) ||
                      (survey?.NewVersion && !survey?.ProgressedSurveyId)
                    "
                  >
                    {{ dataSquidex?.buttonsSurveys?.startNewVersionLabel }}
                  </h6>
                  <h6 class="fw-600 mb-12-px color-N-700" v-else>
                    {{
                      survey?.ProgressedSurveyId
                        ? dataSquidex?.buttonsSurveys?.continueLabel
                        : dataSquidex?.buttonsSurveys?.startLabel
                    }}
                  </h6>
                  <router-link
                    v-if="survey?.ProgressedSurveyId && !survey?.NewVersion"
                    :to="{
                      name: 'survey',
                      params: {
                        surveyId: survey?.ProgressedSurveyId,
                        surveyName: survey?.Name,
                        categorySurveyId: survey?.Id,
                      },
                    }"
                    class="btn btn-primary btn-md w-100"
                    type="button"
                  >
                    {{ dataSquidex?.buttonsSurveys?.continueBtn }}
                  </router-link>
                  <button
                    v-else
                    @click="StartSurvey(survey?.SurveyVersionId, survey?.Name, survey?.Id)"
                    class="btn btn-primary btn-md w-100"
                    type="button"
                  >
                    {{ dataSquidex?.buttonsSurveys?.startBtn }}
                  </button>
                </div>
              </div>
            </div>
          </div>
        </div>
        <div class="col-12 col-xl-6 ps-xl-5">
          <StepsComponent
            :activeStep="index + 1"
            :total="surveys.Count"
            :stepName="dataSquidex.stepWord"
          ></StepsComponent>
          <h1 class="title">{{ survey.Name }}</h1>
          <h4>
            <p>
              {{ survey.Description }}
            </p>
          </h4>
        </div>
      </div>
      <hr />
    </div>
  </div>
  <div class="container-lg px-3" v-if="surveys?.Items.length == 0 && loaders.areSurveysLoaded">
    <NoContentSurveys></NoContentSurveys>
  </div>
  <SeeQuestionAnswerModalComponent
    @reset="ResetOcctetAnswer()"
    :option="selectedAnswer"
    :oxyResponse="oxyResponse"
    :question="selectedQuestion"
  ></SeeQuestionAnswerModalComponent>
  <SurveyModalComponent @getSurveys="GetSurveys" :surveyId="specialSurveyId"></SurveyModalComponent>
</template>
<script>
import oxiStore from '@/store/oxi'
import StepsComponent from '@/components/Others/Survey/StepsComponent.vue'
import SeeQuestionAnswerModalComponent from '@/components/Modals/SeeQuestionAnswerModalComponent.vue'
import RichTextComponent from '@/components/RichTextComponent.vue'
import { getSurveysUserQuery } from '@/graphs/surveysUserGraph'
import { Dropdown } from 'bootstrap'
import NoContentSurveys from '@/components/noDataState/NoContentSurveys.vue'
import SurveyModalComponent from '@/components/Modals/SurveyModalComponent.vue'
export default {
  name: 'Surveys',
  components: {
    StepsComponent,
    SeeQuestionAnswerModalComponent,
    RichTextComponent,
    NoContentSurveys,
    SurveyModalComponent,
  },
  computed: {
    mainSurveys() {
      return this.surveys?.Items.filter((item) => item.ContentTag != 'collection')
    },
    surveysWithNewVersion() {
      return this.surveys?.Items?.filter((item) => item?.NewVersion) ?? []
    },
    hasNewVersion() {
      return this.surveysWithNewVersion.length > 0
    },
    btnTextDataCollectionDataSurvey() {
      const progress = this.surveyDetails?.ProgressedSurveyId
      const newVersion = this.surveyDetails?.NewVersion
      const nrFinished = this.surveyDetails?.NumberOfFinishedSurveys
      if ((progress && newVersion) || (!progress && newVersion)) {
        return this.dataSquidex?.dataCollectionNewVersionBtn
      }

      if ((progress && nrFinished === 0) || (progress && nrFinished > 0)) {
        return this.dataSquidex?.dataColectionContinueBtn
      }
      if (!progress && nrFinished > 0) {
        return this.dataSquidex?.dataCollectionFinishBtn
      }

      return this.dataSquidex?.dataColectionBtn
    },
  },
  data() {
    return {
      specialSurveyId: null,
      surveyDetails: {},
      dataSquidex: {},
      oxyResponse: false,
      filter: {
        PageSize: 4,
        PageNumber: 1,
        OrderBy: '',
        SearchText: '',
      },
      loaders: {},
      organisationToEdit: {},
      surveys: {
        NumberOfPages: 1,
        Count: null,
        Items: [],
      },
      selectedQuestion: null,
      selectedAnswer: null,
      abortController: null,

      options: {
        recommendations: [
          {
            Name: 'Is Your Company Aligned with the Requirements',
            Text: `<body>
  <h4 class="mb-2">What is it?</h4>
  <p class="mb-2">The EU regulation that sets cybersecurity requirements for products with digital elements (hardware and software) placed on the EU market.</p>

  <h4 class="mb-2">Main Objectives</h4>
  <ul class="mb-2">
    <li>Increasing the security of digital products throughout their entire lifecycle.</li>
    <li>Protecting consumers against cyber threats.</li>
    <li>Imposing clear rules for manufacturers and economic operators.</li>
    <li>Supervision and enforcement of compliance.</li>
  </ul>

  <h4 class="mb-2">Scope</h4>
  <ul class="mb-2">
    <li>Products with digital elements that can connect to networks or other devices.</li>
    <li>Includes consumer electronics, software, industrial systems, critical infrastructures.</li>
    <li>Manufacturers, importers, and distributors in the EU or selling to the EU market.</li>
  </ul>

  <h4 class="mb-2">Manufacturers' Obligations</h4>
  <ul class="mb-2">
    <li>Cyber risk assessment.</li>
    <li>Secure-by-design development and engineering.</li>
    <li>Technical documentation and EU declaration of conformity.</li>
    <li>Managing and reporting vulnerabilities and incidents.</li>
    <li>Providing security updates for at least 5 years.</li>
  </ul>

  <h4 class="mb-2">Product Classification</h4>
  <ol>
    <li>Standard products – self-assessment.</li>
    <li>Important products (Class I) – self-assessment + EU declaration.</li>
    <li>Critical products (Class II) – assessment by a notified body.</li>
  </ol>
  <p class="mb-2">Compliant products receive the CE marking.</p>

  <h4 class="mb-2">Key Dates</h4>
  <ul class="mb-2">
    <li>December 10, 2024: entry into force.</li>
    <li>December 11, 2027: full application of obligations.</li>
  </ul>

  <h4 class="mb-2">Sanctions</h4>
  <ul class="mb-2">
    <li>Fines up to €15 million or 2.5% of global annual turnover for manufacturers.</li>
    <li>Smaller fines for other economic operators.</li>
  </ul>

  <h4 class="mb-2">Exceptions</h4>
  <ul class="mb-2">
    <li>Medical devices, vehicles, aviation and maritime products, and defense-related products.</li>
  </ul>
</body>
`,
          },
          {
            Name: 'Why is it important to know if my product falls under the CRA',
            Text: `<body>
  <section class="mb-2">
    <h4 class="mb-2">Legal Compliance</h4>
    <p>If your product is subject to the CRA and you don’t comply, you risk <strong>heavy fines</strong> (up to €15 million or 2.5% of global turnover).</p>
  </section>

  <section class="mb-2">
    <h4 class="mb-2">Security by Design Requirements</h4>
    <p>You must ensure <strong>mandatory cybersecurity measures</strong> are built into your product from the start—design, development, updates, and beyond.</p>
  </section>

  <section class="mb-2">
    <h4 class="mb-2">Time to Prepare</h4>
    <p>The CRA allows time until <strong>December 2027</strong> for full compliance. Early identification gives you a head start to update processes and plan accordingly.</p>
  </section>

  <section class="mb-2">
    <h4 class="mb-2">Market Access</h4>
    <p>Non-compliant products may be <strong>barred from the EU market</strong>. Meeting CRA requirements ensures your product can be legally sold with the <strong>CE mark</strong>.</p>
  </section>

  <section class="mb-2">
    <h4 class="mb-2">Product Classification</h4>
    <p>Different rules apply for <strong>standard, important, or critical</strong> products. Misclassification can lead to delays or missed obligations.</p>
  </section>

  <section class="mb-2">
    <h4 class="mb-2">Supply Chain Impact</h4>
    <p>Partners and customers may request <strong>proof of CRA compliance</strong>. It’s essential for maintaining trust and collaboration in the digital supply chain.</p>
  </section>

</body>`,
          },
          {
            Name: 'Who should check if they are subject to the CRA?',
            Text: `<body>
  <section class="mb-2">
    <ul>
      <li><strong>Manufacturers</strong> of products with digital elements sold or used in the EU.</li>
      <li><strong>Importers</strong> who bring hardware or software products into the EU market.</li>
      <li><strong>Distributors</strong> that handle or resell digital products within the EU.</li>
      <li><strong>Software developers</strong> offering downloadable apps, SaaS tools, or firmware updates.</li>
      <li><strong>IoT device producers</strong>, including smart home, health, and industrial equipment makers.</li>
      <li><strong>Companies outside the EU</strong> that market digital products to EU customers (B2B or B2C).</li>
      <li><strong>Startups</strong> and SMEs launching connected or embedded systems in the EU.</li>
    </ul>
    <p>If your product includes connectivity or software functionality and is sold in the EU, it is your responsibility to verify CRA applicability.</p>
  </section>

</body>
`,
          },

          {
            Name: 'Who can complete the CRA surveys?',
            Text: `<body>
  <section class="mb-2">
    <h4 class="mb-2">Recommended Roles:</h4>
    <ul>
      <li><strong>IT Manager or CISO</strong> – for technical and cybersecurity-related questions.</li>
      <li><strong>Product Manager or Software Developer</strong> – for questions about digital features and product architecture.</li>
      <li><strong>Compliance Officer</strong> – for legal, regulatory, and CE marking responsibilities.</li>
      <li><strong>General Manager / CEO</strong> – especially in SMEs where roles may overlap.</li>
    </ul>
  </section>

  <section>
    <h4 class="mb-2">What Matters Most:</h4>
    <ul>
      <li>The person must have <strong>sufficient knowledge</strong> about the product and security posture.</li>
      <li>They should be <strong>internally authorized</strong> to respond on behalf of the company.</li>
      <li>No external certification is required, but answers should be <strong>accurate, verifiable, and accountable</strong>.</li>
    </ul>
  </section>

</body>`,
          },
          {
            Name: 'Can I complete the maturity assessment myself, or do I need an authorized person?',
            Text: `<body>

  <section>
    <p class="mb-2">If your product is a <strong>default product</strong> (i.e., not classified as important or critical), you can complete the maturity assessment yourself.</p>

    <p class="mb-2">However, if your product is classified as <strong>important (Class I or II)</strong> or <strong>critical</strong>, the assessment must be completed by an <strong>authorized person</strong> with expertise in cybersecurity, compliance, or product architecture.</p>

    <p>If you're unsure about your product’s classification, please take <strong>Survey 2: "Self-assessment – Qualification"</strong> to determine the correct category.</p>
  </section>

</body>`,
          },
        ],
      },
    }
  },
  methods: {
    OpenModalSurvey(surveyId) {
      this.$store.commit('SET_LOADER', true)
      this.$axios
        .post(`/api/Survey/startSurvey/${surveyId}`)
        .then((response) => {
          this.specialSurveyId = response.data
          this.$store.commit('SET_LOADER', false)
          $('#surveyModal').modal('show')
        })
        .catch((error) => {
          this.$store.commit('SET_LOADER', false)
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    async GetHomeDataSquidex() {
      const lang = this.$utils.getCookie()
      const query = getSurveysUserQuery(lang)
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.findSurveysPageSingleton?.data
          //remove language
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          this.dataSquidex = cleanData
        })
        .catch((error) => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    ResetOcctetAnswer() {
      if (this.abortController) {
        this.abortController.abort()
      }
      this.selectedQuestion = null
      this.selectedAnswer = null
    },
    ToggleDropdown() {
      const inputEl = this.$refs.dropdownInputAi
      if (inputEl) {
        const dropdown = Dropdown.getOrCreateInstance(inputEl)
        dropdown.toggle()
      }
    },

    StartSurvey(surveyId, surveyName, categorySurveyId) {
      // console.log(categorySurveyId, surveyName)
      this.$axios
        .post(`/api/Survey/startSurvey/${surveyId}`)
        .then((response) => {
          const surveyId = response.data
          this.$router.push({
            name: 'survey',
            params: {
              surveyId: surveyId,
              surveyName: surveyName,
              categorySurveyId: categorySurveyId,
            },
          })
        })
        .catch((error) => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    OpenModalEditCompany() {
      this.$store.commit('SET_LOADER', true)
      const url = this.$route.params.companyId
        ? `/api/Administration/getOrgansation?organisationId=${this.$route.params.companyId}`
        : `/api/Organisation/getOrganisation`
      this.$axios
        .get(url)
        .then((response) => {
          this.$store.commit('SET_LOADER', false)
          this.organisationToEdit = response.data
          this.$route.params.companyId
            ? $('#editCompanyAdminModal').modal('show')
            : $('#editCompanyModal').modal('show')
        })
        .catch(() => {
          this.$store.commit('SET_LOADER', false)
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    GetSurveys(page) {
      this.loaders.areSurveysLoaded = false
      this.filter.PageNumber = 1
      if (page) {
        this.filter.PageNumber = page
      }
      this.surveys = {
        NumberOfPages: 1,
        Count: null,
        Items: [],
      }
      const body = {
        PageSize: this.filter.PageSize,
        PageNumber: this.filter.PageNumber,
        OrderBy: '',
      }
      this.$axios
        .post('/api/Survey/getOrganizationSurveys', body)
        .then((response) => {
          this.surveys = response.data
          this.surveyDetails = this.surveys.Items.find((item) => item?.ContentTag == 'collection')

          this.loaders.areSurveysLoaded = true
        })
        .catch(() => {
          this.loaders.areSurveysLoaded = true
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    OpenModalSeeQuestion(text, question) {
      this.oxyResponse = false
      this.selectedAnswer = text
      this.selectedQuestion = question
      $('#seeQuestionAnswer').modal('show')
    },
    async SendQuestionToOxy() {
      const prompt =
        this.dataSquidex?.askOxyQuestion?.msg1 +
        this.filter.SearchText +
        this.dataSquidex?.askOxyQuestion?.msg2

      oxiStore.commit('PREPARE_OXI', {
        introductionText: '',
        title: this.filter.SearchText,
        description: '',
        prompt,
      })
    },
  },
  created() {
    this.GetHomeDataSquidex()
    this.GetSurveys()
  },
}
</script>
<style scoped>
.card-blue {
  padding: 32px;
  background: linear-gradient(138.2deg, #1f82be, #0a4a71);
  box-shadow: 0 5px 12px 1px #78787833;
  border-radius: 16px;
  color: #fff;
  font-size: 18px;
  position: relative;
  overflow: hidden;
}
.card-blue :deep(p:last-of-type) {
  margin-bottom: 0px;
}
.card-blue div:first-of-type {
  position: relative;
  z-index: 1;
}
.card-blue .corner-right {
  position: absolute;
  z-index: 0;
  top: 0px;
  right: 0px;
  height: 100%;
}
.card-blue .corner-left {
  position: absolute;
  z-index: 0;
  top: 0px;
  left: 0px;
}

.blue-bg {
  background-image: url('@/assets/images/surveys-blue-bg.webp');
  min-height: 600px;
  margin-top: -20px;
}

/*----------------------------------------------------*/
.absolute-btns {
  position: absolute;
  left: 50%;
  transform: translateX(-50%);
  bottom: 100px;
  width: 100%;
}

.title {
  color: var(--neutral-900);
  font-size: 36px;
  font-weight: 600 !important;
  font-family: 'Roboto Condensed';
  margin-bottom: 8px;
  margin-top: 40px;
}

@media (min-width: 1200px) {
  .title {
    font-size: 48px;
    margin-bottom: 16px;
  }
}

.col-min-height {
  min-height: 380px;
}

.img-section {
  width: 100%;
}

@media (min-width: 380px) {
  .absolute-btns {
    bottom: 70px;
  }
}

@media (min-width: 576px) {
  .absolute-btns {
    bottom: 40px;
  }
}

@media (min-width: 768px) {
  .absolute-btns {
    bottom: 134px;
  }

  .img-section {
    width: auto;
  }

  .absolute-btns {
    padding: 0px 120px;
  }
}

@media (min-width: 768px) {
  .absolute-btns {
    bottom: 60px;
  }

  .img-section {
    width: 100%;
  }
}

@media (min-width: 1400px) {
  .absolute-btns {
    padding: 0px 120px;
    bottom: 75px;
  }
}

.pt-80-px {
  padding-top: 80px;
}

.container-text {
  text-align: center;
  max-width: 916px;
}

.custom.dropdown input {
  height: 48px;
  border: none;
  border-radius: 8px;
  box-shadow: 0px 8px 16px 0px rgba(157, 157, 157, 0.16);
  width: 100%;
  padding-left: 46px;
}

.custom.dropdown input:focus-visible {
  outline: none;
  box-shadow: 0px 8px 16px 0px rgba(157, 157, 157, 0.5);
}

.custom.dropdown .search {
  position: absolute;
  left: 12px;
  top: 12px;
}

.arrow {
  width: 24px !important;
  height: 24px !important;
  position: absolute;
  right: 12px;
  top: 12px;
  cursor: pointer;
}

.dropdown-menu {
  width: 100%;
  border: none;
  padding: 16px 12px;
  --bs-dropdown-zindex: 11;
  box-shadow: 0px 16px 40px 0px rgba(53, 53, 53, 0.16);
}

.dropdown-category {
  font-size: 13px;
  text-transform: uppercase;
  margin-bottom: 8px;
}

.question {
  font-size: 15px;
  color: var(--neutral-700);
  display: flex;
  align-items: start;
  justify-content: space-between;
  gap: 10px;
  padding: 8px;
  margin-bottom: 8px;
  cursor: pointer;
}

.question:hover {
  background-color: rgba(248, 249, 253, 1);
  border-radius: 8px;
}

.custom.dropdown hr {
  color: var(--neutral-100);
  opacity: 1;
  margin-bottom: 16px;
}

.white-box {
  margin-top: 60px;
  min-height: 218px;
  box-shadow: 0px 12px 64px 0px rgba(100, 135, 158, 0.16);
  padding: 35px 60px;
  display: flex;
  align-items: center;
  position: relative;
  overflow-x: clip;
}

h3 {
  font-size: 24px;
  font-weight: 600;
  color: var(--neutral-900);
}

.blue-form-desktop {
  position: absolute;
  height: 100%;
  right: 0px;
  width: 50%;
}

.blue-form-mobile {
  position: absolute;
  height: 100%;
  right: 0px;
  width: auto;
}

.girl-image {
  position: relative;
}

@media (min-width: 768px) {
  .girl-image {
    position: absolute;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
  }
}

.text-truncate-2 {
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}
</style>
