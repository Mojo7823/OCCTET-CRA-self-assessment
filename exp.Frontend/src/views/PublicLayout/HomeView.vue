<template>
  <MenuComponent @scroll="ScrollToSection" @scroll-mobile="ScrollToSectionMobile"></MenuComponent>
  <HeroSectionComponent
    :dataSquidex="dataSquidex?.section1"
    @scroll="ScrollToSection"
    id="home"
  ></HeroSectionComponent>

  <div class="bg-light-2">
    <AboutComponent :dataSquidex="dataSquidex?.section2"></AboutComponent>
    <div id="register">
      <RegisterCompanyComponent></RegisterCompanyComponent>
    </div>
  </div>
  <div class="bg-grey">
    <SelfAssesmentComponent
      :dataSquidex="dataSquidex?.section4"
      :surveyVersionId="surveyVersionId"
    ></SelfAssesmentComponent>
    <SurveyTypesComponent
      :dataSquidex="dataSquidex?.section5"
      @surveyVersionId="SaveSurveyVersion"
      @scroll="ScrollToSection"
      id="surveys"
    ></SurveyTypesComponent>

    <WhyRegisterComponent
      :dataSquidex="dataSquidex?.section6"
      id="whyRegister"
    ></WhyRegisterComponent>
    <FirstRegistrationComponent
      :dataSquidex="dataSquidex?.section7"
      @scroll="ScrollToSection"
    ></FirstRegistrationComponent>

    <LearnMoreComponent :dataSquidex="dataSquidex?.section9"></LearnMoreComponent>

    <FrequentlyAskedComponent
      :dataSquidex="dataSquidex?.section8"
      id="faq"
    ></FrequentlyAskedComponent>
    <ContactUsComponent id="contact"></ContactUsComponent>
    <PartnersComponent :dataSquidex="dataSquidex?.section10"></PartnersComponent>
    <!-- {{ query }} -->
    <!-- {{ dataSquidex }} -->
  </div>
</template>
<script>
import MenuComponent from '@/components/Others/MenuComponent.vue'
import HeroSectionComponent from '@/components/Others/HomePage/HeroSectionComponent.vue'
import AboutComponent from '@/components/Others/HomePage/AboutComponent.vue'
import RegisterCompanyComponent from '@/components/Others/HomePage/RegisterCompanyComponent.vue'
import SelfAssesmentComponent from '@/components/Others/HomePage/EuCyberResilienceComponent.vue'
import SurveyTypesComponent from '@/components/Others/HomePage/SurveyTypesComponent.vue'
import PartnersComponent from '@/components/Others/HomePage/PartnersComponent.vue'
import FirstRegistrationComponent from '@/components/Others/HomePage/FirstRegistrationComponent.vue'
import FrequentlyAskedComponent from '@/components/Others/HomePage/FrequentlyAskedComponent.vue'
import WhyRegisterComponent from '@/components/Others/HomePage/WhyRegisterComponent.vue'
import ContactUsComponent from '@/components/Others/HomePage/ContactUsComponent.vue'
import LearnMoreComponent from '@/components/Others/HomePage/LearnMoreComponent.vue'
import { getHomePageQuery } from '@/graphs/homeGraph'

export default {
  name: '',
  components: {
    MenuComponent,
    HeroSectionComponent,
    AboutComponent,
    RegisterCompanyComponent,
    SurveyTypesComponent,
    PartnersComponent,
    FirstRegistrationComponent,
    WhyRegisterComponent,
    FrequentlyAskedComponent,
    SelfAssesmentComponent,
    ContactUsComponent,
    LearnMoreComponent,
  },
  data() {
    return {
      lang: 'en',
      codeOrganisation: null,
      organisationVat: null,
      emailRequest: null,
      dataSquidex: null,
      surveyVersionId: null,
      loaders: {},
    }
  },
  methods: {
    SaveSurveyVersion(obj) {
      this.surveyVersionId = obj
    },
    async GetHomeDataSquidex() {
      const lang = this.$utils.getCookie()

      const query = getHomePageQuery(lang)
      this.loaders.isSquidexDataLoaded = false
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.findHomePageSingleton?.data
          //remove language
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          //transform images
          cleanData = this.$utils.transformImageFields(cleanData)
          this.dataSquidex = cleanData
          this.loaders.isSquidexDataLoaded = true
        })
        .catch((error) => {
          this.loaders.isSquidexDataLoaded = true
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    ScrollToSection(id) {
      const element = document.getElementById(id)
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
    ScrollToSectionMobile(id) {
      const element = document.getElementById(id)
      if (element) {
        const rect = element.getBoundingClientRect()
        const offset = rect.top + window.pageYOffset - 120

        window.scrollTo({
          top: offset,
          behavior: 'smooth',
        })
      }
    },
  },
  async mounted() {
    const hash = this.$route.hash
    if (hash) {
      setTimeout(() => {
        const el = document.querySelector(hash)
        if (el) {
          el.scrollIntoView({ behavior: 'smooth' })
        }
      }, 100)
    }
    await this.GetHomeDataSquidex()
  },
}
</script>
<style scoped>
.bg-light-2 {
  background-image: url('@/assets/images/bg-light-2.png');
  background-size: cover;
  background-repeat: repeat;
  min-height: 1786px;
}
.bg-grey {
  background-color: #f6f7f9;
}
</style>
