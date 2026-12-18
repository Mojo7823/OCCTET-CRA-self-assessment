<template>
  <div class="overflow-hidden">
    <div class="container-lg survey-types-section p-se-20-px">
      <div v-if="dataSquidex?.title?.textContent && loaders.areSurveysLoaded">
        <RichTextComponent
          class="pb-4 text-center"
          :text="dataSquidex?.title?.textContent"
        ></RichTextComponent>

        <div class="row g-lg-5">
          <div
            class="col-12 col-md-6 col-lg-4 mb-3 mb-lg-0"
            v-for="(item, index) in items"
            :key="index"
          >
            <div class="card h-lg-100">
              <div class="card-body">
                <div>
                  <h5 class="card-title">{{ item.Name }}</h5>
                  <p
                    class="card-text"
                    :title="item.Description.length > 300 ? item.Description : ''"
                  >
                    {{ $utils.TextLimiter(item.Description, 300) }}
                  </p>
                </div>
                <div>
                  <span class="green mt-4 mb-40-px">{{
                    item.IsPublic
                      ? `${dataSquidex?.items?.startLabel}`
                      : `${dataSquidex?.items?.registerLabel}`
                  }}</span>

                  <button
                    v-if="!item.IsPublic"
                    class="btn btn-secondary w-100"
                    @click="$emit('scroll', 'register')"
                    type="button"
                  >
                    {{ dataSquidex?.items?.registerButton }}
                  </button>

                  <button
                    @click="StartSurvey(item.Name)"
                    v-else
                    class="btn btn-secondary w-100"
                    type="button"
                  >
                    {{ dataSquidex?.items?.startButton }}
                  </button>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
      
      <LoaderCardSurveysComponent v-else></LoaderCardSurveysComponent>
      <NoContentCardsContent v-if="items.length == 0"></NoContentCardsContent>
    </div>
  </div>
</template>
<script>
import RichTextComponent from '@/components/RichTextComponent.vue'
import LoaderCardSurveysComponent from '../loaders/LoaderCardSurveysComponent.vue'
import NoContentCardsContent from '@/components/noDataState/NoContentCardsContent.vue'
export default {
  name: '',
  emits: ['scroll', 'surveyVersionId', 'surveyName', 'register'],
  props: {
    dataSquidex: {
      type: Object,
      default: {},
    },
  },
  components: {
    RichTextComponent,
    LoaderCardSurveysComponent,
    NoContentCardsContent,
  },
  data() {
    return {
      items: [],
      surveyVersionId: null,
      loaders: {},
    }
  },
  methods: {
    GetSurveys() {
      this.loaders.areSurveysLoaded = false
      this.$axios
        .get(`/api/Survey/getPublicDetailsSurveys`)
        .then((response) => {
          this.items = response.data.filter((item) => item.ContentTag != 'collection')

          console.log(this.items )

          const item = this.items.find((item) => item?.ContentTag=='awareness')
          if (item) {
            this.GetLastVersionId(item)
          }
          this.loaders.areSurveysLoaded = true
        })
        .catch((error) => {
          this.loaders.areSurveysLoaded = true
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    GetLastVersionId(item) {
      this.$axios
        .get(`/api/Survey/getLastVersionId?surveyId=${item.Id}`)
        .then((response) => {
          this.surveyVersionId = response.data
          const surveyData = {
            VersionId: this.surveyVersionId,
            SurveyName: item.Name,
          }
          this.$emit('surveyVersionId', surveyData)
        })
        .catch(() => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    StartSurvey(name) {
      const surveyId = localStorage.getItem('surveyId')
      if (!surveyId) {
        // const firstSurveyId = import.meta.env.VITE_FIRST_SURVEY_ID
        this.$axios
          .post(`/api/Survey/startPublicSurvey/${this.surveyVersionId}`)
          .then((response) => {
            const surveyId = response.data
            localStorage.setItem('surveyId', JSON.stringify(surveyId))
            this.$router.push({
              name: 'first-survey',
              params: {
                surveyId: surveyId,
                surveyName: name,
              },
            })
          })
          .catch(() => {
            this.$utils.ToastNotifySomethingWentWrong()
          })
      } else {
        this.$router.push({
          name: 'first-survey',
          params: {
            surveyId: surveyId,
            surveyName: name,
          },
        })
      }
    },
  },
  created() {
    this.GetSurveys()
  },
}
</script>
<style scoped>
.survey-types-section {
  padding-bottom: 0px;
}
.title {
  font-size: 36px;
  font-family: 'Roboto Condensed';
  font-weight: 600 !important;
  color: var(--neutral-900);
  text-align: center;
  margin-bottom: 24px;
}
.card {
  border: none;
  border-radius: 16px;
  padding: 16px;
}

.card-title {
  font-size: 28px;
  font-weight: 600 !important;
  margin-bottom: 24px;
}
.card-text {
  font-size: 18px;
  color: var(--neutral-700);
}

.card-body {
  display: flex;
  flex-direction: column;
  justify-content: space-between;
}
@media (min-width: 768px) {
  .h-lg-100 {
    height: 100%;
  }
  .survey-types-section {
    padding-bottom: 50px;
  }
}

@media (min-width: 1200px) {
  .title {
    font-size: 48px;
    margin-bottom: 56px;
  }
  .survey-types-section {
    padding-bottom: 90px;
  }
}
</style>
