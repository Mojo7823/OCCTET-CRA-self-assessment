<template>
  <div class="row align-items-center maturity-info-area">
    <div class="col-auto">
      <div class="box">
        <svg
          width="22"
          height="22"
          viewBox="0 0 22 22"
          fill="none"
          xmlns="http://www.w3.org/2000/svg"
        >
          <path
            d="M19.0679 7.14657C20.0219 9.14187 20.203 11.4198 19.5762 13.5408C18.9495 15.6618 17.5593 17.4754 15.674 18.6317C13.7887 19.7879 11.5419 20.2049 9.36722 19.802C7.19258 19.3991 5.24426 18.205 3.89828 16.4501C2.5523 14.6951 1.90409 12.5039 2.07873 10.2991C2.25338 8.09439 3.23851 6.03249 4.844 4.51138C6.44949 2.99027 8.56152 2.11778 10.7725 2.0623C12.9834 2.00681 15.1365 2.77227 16.8163 4.21094L18.7645 2.26188C18.8935 2.13288 19.0685 2.06041 19.2509 2.06041C19.4334 2.06041 19.6083 2.13288 19.7373 2.26188C19.8663 2.39088 19.9388 2.56585 19.9388 2.74829C19.9388 2.93073 19.8663 3.10569 19.7373 3.23469L11.4873 11.4847C11.3583 11.6137 11.1834 11.6862 11.0009 11.6862C10.8185 11.6862 10.6435 11.6137 10.5145 11.4847C10.3855 11.3557 10.313 11.1807 10.313 10.9983C10.313 10.8159 10.3855 10.6409 10.5145 10.5119L12.8967 8.12969C12.2511 7.70272 11.4803 7.50612 10.709 7.57174C9.93781 7.63736 9.21129 7.96134 8.6471 8.49125C8.08291 9.02116 7.71407 9.72597 7.60029 10.4916C7.48652 11.2572 7.63447 12.0388 8.02018 12.7099C8.4059 13.3809 9.00682 13.9022 9.72565 14.1892C10.4445 14.4763 11.2391 14.5123 11.981 14.2915C12.7229 14.0708 13.3685 13.606 13.8134 12.9727C14.2583 12.3393 14.4764 11.5743 14.4324 10.8015C14.4273 10.7112 14.4401 10.6208 14.4699 10.5355C14.4998 10.4501 14.5462 10.3715 14.6064 10.304C14.6667 10.2366 14.7396 10.1817 14.8211 10.1425C14.9025 10.1032 14.9909 10.0804 15.0812 10.0753C15.2636 10.0651 15.4425 10.1277 15.5787 10.2493C15.6461 10.3096 15.701 10.3825 15.7403 10.464C15.7795 10.5455 15.8023 10.6339 15.8074 10.7241C15.8701 11.8179 15.5577 12.9004 14.9218 13.7926C14.2859 14.6848 13.3647 15.3333 12.3103 15.6309C11.2559 15.9286 10.1316 15.8576 9.123 15.4297C8.11445 15.0017 7.2821 14.2425 6.76352 13.2774C6.24495 12.3123 6.07119 11.1991 6.27097 10.1219C6.47074 9.0447 7.0321 8.06788 7.86225 7.35293C8.6924 6.63797 9.74165 6.22767 10.8366 6.18984C11.9315 6.152 13.0066 6.4889 13.8841 7.14485L15.8392 5.18977C14.4064 4.00022 12.5847 3.38196 10.7239 3.45373C8.86308 3.5255 7.09438 4.28224 5.75751 5.57861C4.42064 6.87498 3.60986 8.61957 3.4809 10.4773C3.35194 12.335 3.91389 14.1749 5.05882 15.6436C6.20374 17.1122 7.85091 18.1061 9.68397 18.4343C11.517 18.7625 13.4067 18.4018 14.9901 17.4217C16.5734 16.4415 17.7388 14.9109 18.2625 13.1238C18.7861 11.3367 18.631 9.41922 17.8269 7.73954C17.7483 7.57498 17.7383 7.38592 17.799 7.21396C17.8598 7.042 17.9864 6.90122 18.1509 6.82258C18.3155 6.74395 18.5045 6.73391 18.6765 6.79467C18.8485 6.85543 18.9892 6.98201 19.0679 7.14657Z"
            fill="#14181F"
          />
        </svg>
      </div>
    </div>
    <div class="col ps-0">
      <div class="title">
        <div v-html="displayedInformation"></div>
      </div>
    </div>
  </div>
</template>
<script>
import { getMaturityLevelsQuery } from '@/graphs/maturityLevelsGraph'
export default {
  props: {
    score: {
      type: String,
      default: '',
    },
    text: {
      type: String,
      default: '',
    },
  },
  data() {
    return {
      maturityLevels: [],
    }
  },
  computed: {
    maturityLevelByScore() {
      return this.GetMaturityLevel(this.score)
    },
    displayedInformation() {
      return this.text
        .replace('{score}', `<span class='info-score'>${this.score}</span>`)
        .replace(
          '{maturityLevel}',
          `<span class='info-level'>${this.maturityLevelByScore?.name}</span>`,
        )
    },
  },
  methods: {
    GetMaturityLevel(score) {
      const value = Number(score)

      return (
        this.maturityLevels.find((level) => {
          const [min, max] = level.interval.split(',').map(Number)

          return value >= min && value < max
        }) || null
      )
    },
    async GetHomeDataSquidex() {
      const lang = this.$utils.getCookie()

      const query = getMaturityLevelsQuery(lang)
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.queryMaturityLevelsByScoreContents
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          cleanData = this.$utils.transformImageFields(cleanData)
          this.maturityLevels = cleanData.map((item) => item.data)
        })
        .catch((error) => {
          console.log(error)
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
  },
  created() {
    this.GetHomeDataSquidex()
  },
}
</script>
<style>
.maturity-info-area .info-score {
  color: #0081c5;
}
.maturity-info-area .info-level {
  color: #0081c5;
}
</style>
<style scoped>
.box {
  width: 44px;
  height: 44px;
  background-color: var(--neutral-100);
  border-radius: 7px;
  display: flex;
  align-items: center;
  justify-content: center;
}
.title {
  font-family: Roboto;
  font-weight: 600;
  font-style: SemiBold;
  font-size: 18px;
  line-height: 110.00000000000001%;
  letter-spacing: 0%;
  color: #323c49;
}
</style>
