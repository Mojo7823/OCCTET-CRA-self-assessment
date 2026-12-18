<template>
  <div class="top-menu">
    <div class="row align-items-center h-100 w-100">
      <div class="col-auto">
        <router-link
          :to="{
            name: 'home',
          }"
        >
          <img class="logo-occtet" src="@/assets/images/logo-small.svg" alt="logo-occtet" />
        </router-link>
      </div>
      <div class="col-auto ms-lg-5 d-none d-sm-block" v-if="$route.name != 'first-survey'">
        <button type="button" class="btn btn-dark btn-md" @click="OpenModalEditCompany()">
          {{ dataSquidex?.editCompanyBtn }}
        </button>
      </div>
      <div class="col"></div>
      <div class="col-auto">
        <LanguageDropdownComponent></LanguageDropdownComponent>
      </div>
      <div class="col-auto d-none d-md-block">
        <img height="32px" src="@/assets/images/EU-logo1.svg" alt="logo-eu" />
      </div>
      <div class="col-auto d-none d-lg-block">
        <img height="32px" src="@/assets/images/EU-logo2.svg" alt="logo-eccc" />
      </div>
    </div>
  </div>
  <EditCompanyModalComponent
    :fields="dataSquidex?.modal[0]?.data"
    :copyCompany="organisationToEdit"
  ></EditCompanyModalComponent>
</template>
<script>
import EditCompanyModalComponent from '../Modals/EditCompanyModalComponent.vue'
import LanguageDropdownComponent from './LanguageDropdownComponent.vue'
import { getEditCompanyUserQuery } from '@/graphs/editCompanyUserGraph'
export default {
  name: '',
  components: {
    EditCompanyModalComponent,
    LanguageDropdownComponent,
  },
  data() {
    return {
      organisationToEdit: null,
      dataSquidex: null,
      loaders: {},
    }
  },
  methods: {
    async GetHomeDataSquidex() {
      const lang = this.$utils.getCookie()
      const query = getEditCompanyUserQuery(lang)
      this.loaders.isSquidexDataLoaded = false
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.findEditCompanyUserSingleton?.data
          //remove language
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          this.dataSquidex = cleanData
          this.loaders.isSquidexDataLoaded = true
        })
        .catch((error) => {
          this.loaders.isSquidexDataLoaded = true
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    OpenModalEditCompany() {
      this.$store.commit('SET_LOADER', true)

      this.$axios
        .get(`/api/Organisation/getOrganisation`)
        .then((response) => {
          this.$store.commit('SET_LOADER', false)
          this.organisationToEdit = response.data
          this.organisationToEdit.CompanySize = this.organisationToEdit.CompanySize
          $('#editCompanyModal').modal('show')
        })
        .catch((error) => {
          this.$store.commit('SET_LOADER', false)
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
.top-menu {
  height: 65px;
  width: 100%;
  background-color: #14181f;
  padding: 0px 20px;
  position: fixed;
  z-index: 12;
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.logo-occtet {
  width: 133px;
}

img:not(.logo-occtet) {
  filter: invert(99%) sepia(1%) saturate(521%) hue-rotate(71deg) brightness(114%) contrast(112%);
}
@media (min-width: 768px) {
  .top-menu {
    padding: 0px 4%;
  }
}
@media (min-width: 1650px) {
  .top-menu {
    display: block;
  }
}
</style>
