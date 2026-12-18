<template>
  <MenuSecondaryPage></MenuSecondaryPage>
  <div class="hero-bg">
    <img class="hero-bg-curve" src="@/assets/images/hero-bg-curve.webp" alt="" />
  </div>
  <div class="text-position p-se-20-px">
    <div class="pt-104-px container-md">
      <div class="row">
        <div class="col-12 col-xl-6 z-index-1">
          <h1 class="title">{{ dataSquidex?.title }}</h1>
        </div>
      </div>
      <div class="white-box my-3 li-fs-15">
        <RichTextComponent class="pb-4" :text="dataSquidex?.text?.textContent"></RichTextComponent>
      </div>
    </div>
  </div>
</template>
<script>
import MenuSecondaryPage from '@/components/Others/MenuSecondaryPageComponent.vue'
import { getCraComplianceQuery } from '@/graphs/craCompliancePageGraph'
import RichTextComponent from '@/components/RichTextComponent.vue'
export default {
  name: '',
  components: {
    MenuSecondaryPage,
    RichTextComponent,
  },
  data() {
    return {
      filter: {
        Content: '',
      },
      dataSquidex: null,

      loaders: {},
    }
  },
  methods: {
    async GetHomeDataSquidex() {
      const lang = this.$utils.getCookie()
      const query = getCraComplianceQuery(lang)
      this.loaders.isSquidexDataLoaded=false
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.findCraCompliancePageSingleton?.data
          //remove language
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          this.dataSquidex = cleanData
          this.loaders.isSquidexDataLoaded=true
        })
        .catch((error) => {
          this.loaders.isSquidexDataLoaded=true
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
  },
  created() {
    this.GetHomeDataSquidex()
  },
}
</script>
<style scoped>
.btn.arrow {
  position: absolute;
  left: 14px;
  top: 8px;
  background-image: url('@/assets/images/magnifier-icon.svg');
  background-size: contain;
  height: 32px;
  width: 56px;
  background-repeat: no-repeat;
  transition: all 0.3s;
}

.container-md.margin {
  margin-top: -100px;
  margin-bottom: 36px;
}

.white-box {
  position: relative;
  z-index: 2;
  color: var(--neutral-900);
  font-size: 15px;
  padding: 40px;
}

.pt-104-px {
  padding-top: 104px;
}
.hero-bg {
  background-image: url('@/assets/images/hero-section-bg-mobile.svg');
  background-size: cover;
  background-repeat: no-repeat;
  background-position: right;
  height: 479px;
  position: relative;
}

.hero-bg-curve {
  position: absolute;
  bottom: -20px;
  width: 100%;
  height: 78px;
}

.title {
  font-size: 36px;
  color: #ffffff;
  line-height: 110.00000000000001%;
  margin-bottom: 22px;
  font-weight: 600 !important;
  font-family: 'Roboto Condensed';
}

.subtitle {
  color: #ffffff;
  opacity: 80%;
  margin-bottom: 40px;
  font-size: 15px;
}

.custom-not-found {
  z-index: 5;
  position: relative;
  margin-top: 100px !important;
}

@media (min-width: 768px) {
  .hero-bg {
    background-image: url('@/assets/images/bg-secondary-page.webp');
  }
}

@media (min-width: 992px) {
  .container-md.margin {
    margin-top: -230px;
  }
  .title {
    font-size: 60px;
    text-transform: uppercase;
  }
  .subtitle {
    color: #ffffff;
    opacity: 80%;
    margin-bottom: 64px;
    font-size: 13px;
  }
  .hero-bg {
    height: 629px;
  }
}
@media (min-width: 1200px) {
  .hero-bg {
    height: 587px;
  }
  .hero-bg-curve {
    bottom: -91px;
    width: 100%;
    height: 271px;
  }
}

@media (min-width: 1400px) {
  .hero-bg-curve {
    bottom: -36px;
    width: 100%;
    height: 342px;
  }
}

.hero-bg {
  background-image: url('@/assets/images/hero-section-bg-mobile.svg');
  background-size: cover;
  background-repeat: no-repeat;
  background-position: right;
  height: 479px;
  position: relative;
  width: 100%;
  z-index: 1;
  position: fixed;
}

.hero-bg-curve {
  position: absolute;
  bottom: -20px;
  width: 100%;
  height: 78px;
}

@media (min-width: 768px) {
  .hero-bg {
    background-image: url('@/assets/images/bg-secondary-page.webp');
  }
}

@media (min-width: 992px) {
  .hero-bg {
    height: 629px;
  }
}

@media (min-width: 1200px) {
  .hero-bg {
    height: 658px;
  }
  .hero-bg-curve {
    bottom: -91px;
    width: 100%;
    height: 271px;
  }
}

@media (min-width: 1400px) {
  .hero-bg-curve {
    bottom: -36px;
    width: 100%;
    height: 342px;
  }
}
</style>
