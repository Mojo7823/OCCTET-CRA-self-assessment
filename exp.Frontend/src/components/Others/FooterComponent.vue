<script setup>
import { version } from '../../../package.json'
</script>
<template>
  <div class="footer">
    <div class="container-lg">
      <div class="row mb-20-px">
        <div class="col-12 col-sm-auto text-center text-sm-start">
          <router-link
            :to="{
              name: 'home',
            }"
          >
            <span class="logo-occtet" :style="{ '--app-version': `'${version}'` }">
              <img class="w-auto mt-3 logo-app" src="@/assets/images/logo-small.svg" alt="" />
            </span>
          </router-link>
        </div>
        <div class="col-12 col-sm">
          <div
            class="d-flex wrap justify-content-center mt-3 justify-content-sm-end gap-3 gap-lg-5"
          >
            <img height="42px" src="@/assets/images/EU-logo1.svg" alt="logo-eu" />
            <img height="42px" src="@/assets/images/EU-logo2.svg" alt="logo-eccc" />
          </div>
        </div>
      </div>
      <div class="row">
        <div class="col pe-lg-5">
          <h6 class="color-white mt-2 mt-lg-4 mt-sm-0">
            <RichTextComponent :text="dataSquidex?.text.textContent"></RichTextComponent>
          </h6>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { getFooterQuery } from '@/graphs/footerGraph'
import RichTextComponent from '../RichTextComponent.vue'
export default {
  name: '',
  data() {
    return {
      dataSquidex: null,
      loaders: {},
    }
  },
  components: {
    RichTextComponent,
  },
  methods: {
    async GetFooterItems() {
      const lang = this.$utils.getCookie()
      const query = getFooterQuery(lang)
      this.loaders.isSquidexDataLoaded = false
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.findFooterSingleton?.data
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
  },
  created() {
    this.GetFooterItems()
  },
}
</script>
<style scoped>
.logo-occtet {
  position: relative;
  display: block;
}
.logo-occtet::after {
  position: absolute;
  content: var(--app-version);
  bottom: -6px;
  right: 0;
  color: white;
  font-size: 11px;
  display: block;
}
.footer {
  background-color: var(--neutral-900);
  min-height: 136px;
  padding: 20px 0px 20px 0px;
  width: 100%;
}

img:not(.logo-app) {
  filter: invert(99%) sepia(1%) saturate(521%) hue-rotate(71deg) brightness(114%) contrast(112%);
}
@media (max-width: 576px) {
  h6 {
    font-size: 12px;
    text-align: center;
  }
}
</style>
