<template>
  <div class="container-lg eu-resilience-section p-se-20-px">
    <div class="row">
      <div class="col-12 col-md-6 d-flex align-items-center">
        <div class="position-relative" v-if="dataSquidex[2]?.simpleImage">
          <img class="img-form" :src="dataSquidex[2]?.simpleImage" alt="" />
          <button class="btn btn-primary" type="button" @click="StartSurvey()">
            {{ dataSquidex[0]?.plainText }}
          </button>
        </div>
        <LoaderImageComponent v-else></LoaderImageComponent>
      </div>
      <div class="col-12 col-md-6 col-lg">
        <CollapseComponent v-if="dataSquidex[1]" :data-squidex="dataSquidex[1]"></CollapseComponent>
        <LoaderTextComponent class="mt-5" v-else></LoaderTextComponent>
      </div>
    </div>
  </div>
</template>
<script>
import RichTextComponent from '@/components/RichTextComponent.vue'
import CollapseComponent from '../CollapseComponent.vue'
import LoaderTextComponent from '@/components/Loaders/LoaderTextComponent.vue'
import LoaderImageComponent from '../loaders/LoaderImageComponent.vue'
export default {
  name: '',
  props: {
    surveyVersionId: {
      default() {
        return null
      },
    },
    surveyName: String,
    dataSquidex: {
      type: Object,
      default: {},
    },
  },
  components: {
    RichTextComponent,
    CollapseComponent,
    LoaderTextComponent,
    LoaderImageComponent,
  },

  data() {
    return {}
  },
  methods: {
    StartSurvey() {
      const surveyId = localStorage.getItem('surveyId')
      if (!surveyId && !this.surveyVersionId?.VersionId) return
      if (!surveyId) {
        this.$axios
          .post(`/api/Survey/startPublicSurvey/${this.surveyVersionId?.VersionId}`)
          .then((response) => {
            const surveyId = response.data
            localStorage.setItem('surveyId', JSON.stringify(surveyId))
            this.$router.push({
              name: 'first-survey',
              params: {
                surveyId: surveyId,
                surveyName: this.surveyVersionId?.SurveyName,
              },
            })
          })
          .catch((error) => {
            this.$utils.ToastNotifySomethingWentWrong()
          })
      } else {
        this.$router.push({
          name: 'first-survey',
          params: {
            surveyId: surveyId,
            surveyName: this.surveyVersionId?.SurveyName,
          },
        })
      }
    },
  },
}
</script>
<style scoped>
.eu-resilience-section {
  padding-top: 60px;
  padding-bottom: 60px;
}

.img-form {
  width: 100%;
}
.btn-primary {
  position: absolute;
  left: 50%;
  transform: translateX(-50%);
  bottom: 30px;
}

@media (min-width: 574px) {
  .btn-primary {
    bottom: 120px;
  }
}

@media (min-width: 1200px) {
  .eu-resilience-section {
    padding-top: 90px;
  }
}
</style>
