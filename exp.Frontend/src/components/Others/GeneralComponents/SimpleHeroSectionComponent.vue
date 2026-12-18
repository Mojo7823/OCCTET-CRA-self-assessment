<template>
  <div class="hero-bg-light ">
    <div class="hero-bg">
      <div class="hero-section container-md ">
        <div v-if="dataSquidex?.title" class="row">
          <div class="col-12 col-xl-6 p-se-20-px z-index-1 text-center text-md-start">
            <div class="d-flex align-items-center justify-content-center justify-content-md-start mb-3">
              <img src="@/assets/images/yellow-lines.png" alt="" />
              <h4 class="color-yellow ms-10-px">{{dataSquidex?.label}}</h4>
            </div>
            <h1 class="hero-section-title">
              {{ dataSquidex?.title }}<br class="d-none d-xxl-block" />
              {{ dataSquidex?.title2 }}
            </h1>
            <h3 class="subtitle">
              {{ dataSquidex?.description }}
            </h3>
            <div
              class="d-flex align-items-center justify-content-center justify-content-md-start gap-40-px mt-logos mt-sm-3 mt-md-0 filter-logos flex-wrap"
            >
              <img src="@/assets/images/EU-logo1.svg" alt="logo-eu" />
              <img src="@/assets/images/EU-logo2.svg" alt="logo-eccc" />
            </div>
          </div>
          <div class="col-12 col-xl-6 z-index-1 d-flex align-items-center justify-content-center justify-content-md-end">
            <img class="img-robot" src="@/assets/images/robot-image-with-shadows.png" alt="">
          </div>
        </div>
        <LoaderHeaderSimpleComponent v-else></LoaderHeaderSimpleComponent>
      </div>
      <img class="hero-bg-curve" src="@/assets/images/hero-bg-curve-2.webp" alt="" />
    </div>
  </div>
</template>
<script>
import LoaderHeaderSimpleComponent from '@/components/Loaders/LoaderHeaderSimpleComponent.vue';
export default {
  name: '',
  props: {
    dataSquidex: {
      type: Object,
      default: {},
    },
  },
  components: {
    LoaderHeaderSimpleComponent,
  },
  data() {
    return {
     
    }
  },
}
</script>
<style scoped>
.hero-section {
  padding-top: 104px;
}
.hero-bg {
  background-image: url('@/assets/images/hero-section-bg-mobile.svg');
  background-size: cover;
  background-repeat: no-repeat;
  background-position: right;
  height: 700px;
  position: relative;
}

.hero-bg-curve {
  position: absolute;
  bottom: -8px;
  width: 100%;
  height: 115px;
  display: none;
}

.hero-bg-light {
  background-image: url('@/assets/images/hero-section-bg-light.png');
  background-size: cover;
  background-repeat: repeat;
}

.hero-section-title {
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
.mb-buttons {
  margin-bottom: 95px;
}

.min-width-400-px {
  min-width: 400px;
}

.min-height-15-px {
  min-height: 0px;
}
.img-robot{
  margin-top: 340px;
  width: 300px;
  height: auto;
  position: absolute;
}
@media (min-width: 580px) {
  .hero-bg-curve {
  position: absolute;
  bottom: -3px;
  width: 100%;
  height: 135px;
  display: block;
}
}

@media (min-width: 768px) {
  .hero-bg {
    background-image: url('@/assets/images/hero-section-bg-2.webp');
    
  }
  .min-height-15-px {
    min-height: 15px;
  }
  .img-robot{
  margin-top: 270px;
  width: 400px;
  height: auto;
  position: absolute;
}
}

@media (min-width: 992px) {
  .hero-section-title {
    font-size: 55px;
    text-transform: uppercase;
  }
  .subtitle {
    color: #ffffff;
    opacity: 80%;
    margin-bottom: 64px;
    font-size: 24px;
  }
  .hero-bg {
    height: 629px;
    background-position: top;
  }
  .mb-buttons {
    margin-bottom: 156px;
  }
  .hero-section {
    padding-top: 150px;
  }
}


@media (min-width: 1200px) {
  .hero-bg {
    height: 657px;
  }
  .hero-bg-curve {
    bottom: -91px;
    width: 100%;
    height: 271px;
  }

  .mb-buttons {
    margin-bottom: 44px;
  }
  .img-robot{
    margin-top: 0px;
  width: 545px;
  height: 492px;
}
}

@media (min-width: 1400px) {
  .mb-buttons {
    margin-bottom: 61px;
  }
  .hero-bg-curve {
    bottom: -50px;
    width: 100%;
    height: 213px;
  }
}
.filter-logos img {
  filter: brightness(0) saturate(100%) invert(100%) sepia(100%) saturate(13%) hue-rotate(237deg)
    brightness(104%) contrast(104%);
}

</style>
