<template>
  <div class="text-center mt-5">
    <img width="118" height="118" src="@/assets/images/not-found.webp" alt="" />
    <h1>{{ text}}</h1>
  </div>
</template>
<script>
import { getNotFoundQuery } from '@/graphs/notfoundGraph'
export default {
  name: 'NotFound',
  props: {
    text: {
      type: String,
      default() {
        return this.dataSquidex
      },
    },
  },
  data() {
    return {
        dataSquidex:null,
    }
  },
  methods: {
    async GetHomeDataSquidex() {
      const lang = this.$utils.getCookie()
      const query = getNotFoundQuery(lang)
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.findNotFoundSingleton?.data
          //remove language
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          this.dataSquidex = cleanData
        })
        .catch((error) => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
  },
}
</script>
<style scoped>
h1 {
  font-size: 24px;
  line-height: 26.4px;
  font-weight: 600;
  color: var(--neutral-900);
  margin-top: 24px;
  margin-bottom: 80px;
}
</style>
