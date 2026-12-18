<template>
  <div class="dropdown" v-if="language?.flagImage">
    <button class="btn custom" type="button" data-bs-toggle="dropdown" aria-expanded="false">
      <img :src="language?.flagImage" class="flag dropdown-toggle" alt="" />
    </button>
    <ul class="dropdown-menu" aria-labelledby="dropdownMenuButton1" role="menu">
      <li
        class="pointer"
        v-for="option in languages"
        :key="option"
        :class="{ disabled: activeDefault && !option?.IsDefault }"
      >
      <!-- {{ activeDefault }} {{ option?.IsDefault }} -->
        <div class="dropdown-item" @click="!activeDefault && ChangeLanguage(option)">
          <img
            :src="$utils.ShowDynamicImage(option.flagImage, 'default-flag')"
            class="flag small me-2"
            alt=""
          />{{ option.Name }}
        </div>
      </li>
    </ul>
  </div>
</template>
<script>
import { getLanguagesQuery } from '@/graphs/languagesGraph'
import token from '@/services/token.service'
export default {
  name: '',
  props: {
    activeDefault: Boolean,
  },

  data() {
    return {
      flags: [],
      languages: [],
      language: null,
      testImage: null,
      image:
        '<svg width="50" height="50" viewBox="0 0 50 50" fill="none" xmlns="http://www.w3.org/2000/svg">\n<g clip-path="url(#clip0_9502_31)">\n<path d="M25 50C38.8071 50 50 38.8071 50 25C50 11.1929 38.8071 0 25 0C11.1929 0 0 11.1929 0 25C0 38.8071 11.1929 50 25 50Z" fill="#F0F0F0"/>\n<path d="M5.16794 9.91827C3.20417 12.4733 1.72341 15.4181 0.861206 18.6172H13.8669L5.16794 9.91827Z" fill="#0052B4"/>\n<path d="M49.1388 18.6172C48.2766 15.4182 46.7957 12.4733 44.832 9.91837L36.1333 18.6172H49.1388Z" fill="#0052B4"/>\n<path d="M0.861206 31.6606C1.72351 34.8597 3.20427 37.8045 5.16794 40.3594L13.8666 31.6606H0.861206Z" fill="#0052B4"/>\n<path d="M40.2204 5.30684C37.6655 3.34307 34.7207 1.8623 31.5216 1V14.0056L40.2204 5.30684Z" fill="#0052B4"/>\n<path d="M9.77942 44.9707C12.3344 46.9345 15.2792 48.4152 18.4782 49.2775V36.2721L9.77942 44.9707Z" fill="#0052B4"/>\n<path d="M18.4781 1C15.2791 1.8623 12.3343 3.34307 9.77942 5.30674L18.4781 14.0055V1Z" fill="#0052B4"/>\n<path d="M31.5217 49.2775C34.7208 48.4152 37.6656 46.9345 40.2205 44.9708L31.5217 36.2721V49.2775Z" fill="#0052B4"/>\n<path d="M36.1333 31.6606L44.832 40.3595C46.7957 37.8046 48.2766 34.8597 49.1388 31.6606H36.1333Z" fill="#0052B4"/>\n<path d="M49.7884 21.7392H28.261H28.2609V0.211621C27.1935 0.0726563 26.1052 0 25 0C23.8946 0 22.8065 0.0726563 21.7392 0.211621V21.739V21.7391H0.211621C0.0726563 22.8065 0 23.8948 0 25C0 26.1054 0.0726563 27.1935 0.211621 28.2608H21.739H21.7391V49.7884C22.8065 49.9273 23.8946 50 25 50C26.1052 50 27.1935 49.9274 28.2608 49.7884V28.261V28.2609H49.7884C49.9273 27.1935 50 26.1054 50 25C50 23.8948 49.9273 22.8065 49.7884 21.7392Z" fill="#D80027"/>\n<path d="M31.5217 31.5219L42.6776 42.6777C43.1907 42.1649 43.6801 41.6286 44.1471 41.0728L34.5961 31.5218H31.5217V31.5219Z" fill="#D80027"/>\n<path d="M18.4782 31.5219H18.478L7.32227 42.6776C7.83516 43.1907 8.37139 43.6802 8.92725 44.1472L18.4782 34.596V31.5219Z" fill="#D80027"/>\n<path d="M18.4782 18.4784V18.4782L7.32231 7.32227C6.80923 7.83516 6.31978 8.37139 5.85278 8.92725L15.4039 18.4783L18.4782 18.4784Z" fill="#D80027"/>\n<path d="M31.5217 18.4784L42.6777 7.32237C42.1648 6.80928 41.6286 6.31983 41.0727 5.85294L31.5217 15.404V18.4784Z" fill="#D80027"/>\n</g>\n<path d="M25 0.5C38.531 0.5 49.5 11.469 49.5 25C49.5 38.531 38.531 49.5 25 49.5C11.469 49.5 0.5 38.531 0.5 25C0.5 11.469 11.469 0.5 25 0.5Z" stroke="white"/>\n<defs>\n<clipPath id="clip0_9502_31">\n<path d="M0 25C0 11.1929 11.1929 0 25 0C38.8071 0 50 11.1929 50 25C50 38.8071 38.8071 50 25 50C11.1929 50 0 38.8071 0 25Z" fill="white"/>\n</clipPath>\n</defs>\n</svg>\n',
    }
  },
  methods: {
    async GetFlags() {
      const lang = this.$utils.getCookie()

      const query = getLanguagesQuery(lang)
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.queryLanguagesContents
          //remove language
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          //transform images
          cleanData = this.$utils.transformImageFields(cleanData)
          this.flags = cleanData
        })
        .catch((error) => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    MergeLanguagesWithFlags(languages, squidexData) {
      const flagMap = {}

      squidexData.forEach((item) => {
        const code = item.data?.code
        const flagId = item.data?.flagImage

        if (code && flagId) {
          flagMap[code] = flagId
        }
      })
      return languages.map((lang) => ({
        ...lang,
        flagImage: flagMap[lang.Code] || null,
      }))
    },
    async GetLanguages() {
      try {
        const langRes = await this.$axios.get(`/api/Language/getLanguages`)
        this.languages = langRes.data
        await this.GetFlags()
        this.languages = this.MergeLanguagesWithFlags(this.languages, this.flags)

        const currentLanguage = this.$utils.getCookie()
        this.language = this.languages.find((item) => item.Code === currentLanguage)
        // if (currentLanguage) {
        //   this.language = this.languages.find((item) => item.Code === currentLanguage)
        // } else {
        //   const language = this.languages.find((item) => item.IsDefault === true)
        //   console.log(language.Id)
        //   // localStorage.setItem('language', language.Code)
        //   this.ChangeLanguage(language);
        //   // this.language = language
        // }
      } catch (error) {
        this.$utils.ToastNotifySomethingWentWrong()
      }
    },
    async ChangeLanguage(language) {
      try {
        const response = await this.$axios.post(
          `/api/Auth/setLanguageClaim?languageId=${language.Id}`,
        )
        await this.$store.dispatch('fetchBreadcrumbs')
        await this.$store.dispatch('fetchToastMsg')

        window.location.reload()
      } catch (error) {
        this.$utils.ToastNotifySomethingWentWrong()
      }
    },
  },
  created() {
    this.GetLanguages()
  },
}
</script>

<style scoped>
.btn.custom {
  padding: 0px;
  background-color: #ffffff;
  background-color: transparent;
  border: none;
}
.dropdown-item {
  color: var(--neutral-100);
  font-size: 15px;
}
.dropdown-item:hover {
  background-color: var(--primary-600);
}
.flag {
  width: 30px;
  height: 30px;
  object-fit: cover;
  border: 1px solid #ffffff;
  border-radius: 50%;
}
.flag.small {
  width: 24px;
  height: 24px;
  object-fit: cover;
}
.dropdown-menu {
  background-color: var(--primary-700);
}

.disabled {
  pointer-events: none;
  opacity: 0.5;
  cursor: not-allowed;
}
</style>
