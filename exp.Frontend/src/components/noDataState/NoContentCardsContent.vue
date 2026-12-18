<template>
  <div class="row">
    <div class="col-12 col-sm-6 col-md-4" v-for="x in 3">
      <div class="card mt-lg-5 mb-3">
        <div class="card-body text-center">
          <h1 class="card-title mb-4">{{dataSquidex?.noContent}}</h1>
          <img src="@/assets/images/not-found.webp" alt="" />
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { getNoContentQuery } from '@/graphs/email-templates/noContentGraph';
export default {
  name: '',
  data() {
    return {
      dataSquidex:{},
    }
  },
  methods:{
    async GetHomeDataSquidex() {
      const lang = this.$utils.getCookie()

      const query = getNoContentQuery(lang)
      
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.findNoContentSingleton?.data
          //remove language
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          this.dataSquidex = cleanData
        })
        .catch((error) => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },

  },
  created(){
    this.GetHomeDataSquidex()
  }
}
</script>
<style scoped>
.card-title {
  font-size: 24px;
  font-weight: 600;
  color: var(--neutral-700);
}

.card {
  border: none;
  border-radius: 16px;
  padding: 16px;
  min-height: 270px;
}
.card-body {
  display: flex;
  align-items: center;
  justify-content: center;
  flex-direction: column;
  min-height: 200px;
}

@media (min-width: 576px) {
  .card-body {
    min-height: 340px;
  }
}
</style>
