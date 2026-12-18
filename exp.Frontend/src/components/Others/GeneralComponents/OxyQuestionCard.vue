<template>
  <div class="card ai-chat-card position-relative">
    <img class="blue-form" src="@/assets/images/oxy-card-blue-form.png" alt="" />
    <div class="circle-robot-position">
      <div class="circle-robot-outer" :class="{ 'border-rotating': isLoading }">
        <div class="circle-robot-inner">
          <img src="@/assets/images/robot_question.png" alt="Oxy Robot" />
        </div>
      </div>
    </div>
    <div class="card-content-wrapper">
      <h4 class="fw-600 mb-3">
        {{ dataSquidex.welcomeMessage }}
      </h4>
      <h6 class="color-N-700 mb-20-px">
        {{ dataSquidex.welcomeMessageDescription }}
      </h6>

      <div class="search-and-action-wrapper">
        <!--v-if="!isLoading"-->
        <div class="position-relative">
          <img class="stars" src="@/assets/images/ai-icon-hover.gif" alt="AI generating" />
          <input
            v-model="searchQuery"
            type="text"
            class="form-control mb-20-px"
            :placeholder="dataSquidex.placeholderText"
            @keydown.enter="HandleSearch"
          />
        </div>
        <div class="row align-items-center">
          <div class="col-sm-auto mb-3 mb-sm-0">
            <button
              class="btn btn-primary"
              :disabled="!searchQuery || isLoading"
              @click="HandleSearch"
              type="button"
            >
              {{ dataSquidex.searchText }}
            </button>
          </div>
          <div class="col-auto" v-if="oxyHasSuggested">
            <button
              class="btn btn-arrows px-5"
              @click="ClearOxySuggestions()"
              type="button"
              :disabled="isLoading"
            >
              {{ dataSquidex.clearSuggested }}
            </button>
          </div>
        </div>
      </div>

      <!-- <div class="card-body-custom" ref="textContainer2">
        <div
          class="row align-items-center opacity-75 text-center text-md-start mx-0"
          v-if="isLoading && !hideCarousel"
        >
          <div class="col-12 col-md-auto text-center">
            <img :src="currentStep?.iconImage" alt="Loading step" class="carousel-step-icon" />
          </div>
          <div class="col-12 col-md mt-3 mt-md-0">
            <h3 class="mb-2 fw-700 fs-18-px">{{ currentStep?.label }}</h3>
            <p class="mb-0 text-muted">{{ currentStep?.description }}</p>
          </div>
        </div>

        <div class="py-3">
          <div ref="textContainer" class="color-N-900"></div>
        </div>
      </div> -->
    </div>
  </div>
</template>
<script>
import DOMPurify from 'dompurify'
import { getOxyQuery } from '@/graphs/oxyGraph'
import lottie from 'lottie-web'
const animationPath = new URL('@/assets/images/robot_floating_blink.json', import.meta.url).href

export default {
  emits: ['filter-tools', 'tools-loading'],
  name: 'OxyAiSearchCard',
  props: {
    oxyResponse: {
      type: Boolean,
      default: false,
    },
  },

  data() {
    return {
      searchQuery: '',
      isLoading: false,
      dataSquidex: {},
      hideCarousel: false,
      stopTyping: false,
      displayedTextOxy: '',
      displayedTextQuestion: '',
      typingTimeoutOxy: null,
      typingTimeoutQuestion: null,
      userScrolledUp: false,
      currentIndex: 0,
      intervalId: null,
      steps: [],
      suggestedTools: [],
      oxyHasSuggested: false,
    }
  },

  computed: {
    currentStep() {
      return this.steps[this.currentIndex] || null
    },
  },

  methods: {
    ClearOxySuggestions() {
      this.suggestedTools = []
      this.oxyHasSuggested = false
      this.searchQuery = ''
      this.FilterTools()
    },
    FilterTools() {
      this.$emit('filter-tools', {
        toolsId: this.suggestedTools,
        oxyHasSuggested: this.oxyHasSuggested,
      })
    },
    ToolsAreLoading() {
      this.$emit('tools-loading', this.isLoading)
    },
    async GetHomeDataSquidex() {
      const lang = this.$utils.getCookie()
      const query = getOxyQuery(lang)
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.findOxyModalSingleton?.data
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          cleanData = this.$utils.transformImageFields(cleanData)
          this.dataSquidex = cleanData
          this.steps = this.dataSquidex?.items?.map((item) => item.data) || []
        })
        .catch(() => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },

    async HandleSearch() {
      if (!this.searchQuery.trim() || this.isLoading) return
      this.ResetCardState()
      this.isLoading = true
      this.ToolsAreLoading()
      this.hideCarousel = false
      //this.startCarousel()
      // this.StartShowOxyMessage()
      try {
        const responseData = await this.SimulateApiCall()
        //this.stopCarousel()
        this.suggestedTools = responseData.recommendations || []
        this.oxyHasSuggested = true
        this.FilterTools()
        this.isLoading = false
        this.ToolsAreLoading()
        this.StartShowText(responseData.message)
      } catch (error) {
        //this.stopCarousel()
        this.isLoading = false
        this.ToolsAreLoading()
        this.$utils.ToastNotifySomethingWentWrong()
      }
    },

    async SimulateApiCall() {
      const body = {
        prompt: this.searchQuery,
      }
      // let response = {
      //   message: 'These tools are the best fits for CRA-focused needs in the catalog.',
      //   recommendations: [
      //     '18bf5030-0d57-4e01-93db-2a1101edc5ff',
      //     'c82f2cc0-c312-4d95-9e99-f6fab9af15c7',
      //     'ea3dabc1-8866-4d3b-a509-d4366639dc38',
      //   ],
      // }
      const { data } = await this.$axios.post(`/api/Assistent/ask`, body)
      return data
    },

    ResetCardState() {
      clearTimeout(this.typingTimeoutOxy)
      clearTimeout(this.typingTimeoutQuestion)
      this.stopTyping = true
      this.currentIndex = 0
      this.userScrolledUp = false
      this.displayedTextOxy = ''
      this.displayedTextQuestion = ''
      if (this.$refs.textContainer) {
        this.$refs.textContainer.innerHTML = ''
      }
    },

    ScrollToBottom(force = false) {
      this.$nextTick(() => {
        const el = this.$refs.textContainer2
        if (!el) return
        const threshold = 30
        const isNearBottom = el.scrollHeight - el.scrollTop - el.clientHeight < threshold

        if (!force && this.userScrolledUp && !isNearBottom) return
        el.scrollTo({ top: el.scrollHeight, behavior: 'smooth' })
        if (isNearBottom) this.userScrolledUp = false
      })
    },

    async StartShowText(rawHtmlContent) {
      if (!rawHtmlContent) return
      this.stopTyping = false
      this.hideCarousel = true

      const container = this.$refs.textContainer
      if (!container) return
      container.innerHTML = ''
      this.ScrollToBottom(true)

      const scrollContainer = this.$refs.textContainer2
      if (scrollContainer) {
        scrollContainer.addEventListener('scroll', () => {
          const nearBottom =
            scrollContainer.scrollHeight -
              scrollContainer.scrollTop -
              scrollContainer.clientHeight <
            30
          this.userScrolledUp = !nearBottom
        })
      }

      const parser = new DOMParser()
      const cleanHTML = rawHtmlContent
        .replace(/\\n/g, '\n')
        .replace(/\\t/g, ' ')
        .replace(/\\"/g, '"')
      const doc = parser.parseFromString(cleanHTML, 'text/html')

      const typeNode = async (node, parent) => {
        if (this.stopTyping) return

        if (node.nodeType === Node.TEXT_NODE) {
          const span = document.createElement('span')
          parent.appendChild(span)
          const cleanText = DOMPurify.sanitize(node.textContent)
          let counter = 0
          for (let char of cleanText) {
            if (this.stopTyping) return
            span.textContent += char
            counter++
            if (counter % 5 === 0) {
              this.ScrollToBottom()
            }
            await new Promise((r) => setTimeout(r, 15)) //typing speed
          }
        } else if (node.nodeType === Node.ELEMENT_NODE) {
          const el = document.createElement(node.tagName)
          parent.appendChild(el)
          for (let attr of node.attributes) {
            el.setAttribute(attr.name, attr.value)
          }
          for (let child of Array.from(node.childNodes)) {
            await typeNode(child, el)
          }
        }
      }

      for (let child of Array.from(doc.body.childNodes)) {
        await typeNode(child, container)
        if (this.stopTyping) break
      }
    },

    StartShowOxyMessage() {
      const text = this.dataSquidex?.helloMessage || 'Analyzing request...'
      let index = 0
      this.displayedTextOxy = ''
      const typeNextChar = () => {
        if (index < text.length && !this.stopTyping) {
          this.displayedTextOxy += text[index]
          index++
          this.typingTimeoutOxy = setTimeout(typeNextChar, 30)
        } else {
          this.StartShowQuestion()
        }
      }
      this.stopTyping = false
      typeNextChar()
    },

    StartShowQuestion() {
      if (this.searchQuery) {
        const text = `"${this.searchQuery}"`
        let index = 0
        this.displayedTextQuestion = ''
        const typeNextChar = () => {
          if (index < text.length && !this.stopTyping) {
            this.displayedTextQuestion += text[index]
            index++
            this.typingTimeoutQuestion = setTimeout(typeNextChar, 30)
          }
        }
        typeNextChar()
      }
    },

    startCarousel() {
      this.stopCarousel()
      this.currentIndex = 0
      if (this.steps && this.steps.length > 0) {
        this.intervalId = setInterval(() => {
          this.currentIndex = (this.currentIndex + 1) % this.steps.length
        }, 3000)
      }
    },

    stopCarousel() {
      if (this.intervalId) {
        clearInterval(this.intervalId)
        this.intervalId = null
      }
    },
  },

  created() {
    this.GetHomeDataSquidex()
  },
  mounted() {
    lottie.loadAnimation({
      container: this.$refs.lottieContainer,
      renderer: 'svg',
      loop: true,
      autoplay: true,
      path: animationPath,
    })
  },
  beforeUnmount() {
    this.stopCarousel()
    clearTimeout(this.typingTimeoutOxy)
    clearTimeout(this.typingTimeoutQuestion)
  },
}
</script>
<style scoped>
.circle-robot-position {
  position: relative;
  z-index: 10;
  margin: 0 auto;
  padding: 20px;
}
@media (min-width: 992px) {
  .circle-robot-position {
    position: absolute;
    top: 42px;
    left: -127px;
    padding: 0px;
  }
}

.circle-robot-outer {
  width: 186px;
  height: 186px;
  border-radius: 50%;
  position: relative;
  display: flex;
  align-items: center;
  justify-content: center;
}
.circle-robot-outer::before {
  content: '';
  position: absolute;
  inset: -7px;
  border-radius: 50%;
  padding: 7px;
  background: conic-gradient(
    from 0deg,
    rgba(22, 100, 136, 0) 0%,
    rgba(22, 100, 136, 0.5) 25%,
    #166488 45%,
    #0ba4e9 70%,
    rgba(11, 164, 233, 0) 100%
  );
  -webkit-mask:
    linear-gradient(#fff 0 0) content-box,
    linear-gradient(#fff 0 0);
  -webkit-mask-composite: xor;
  mask-composite: exclude;
}

.circle-robot-outer.border-rotating::before {
  animation:
    spin-border 2s linear infinite,
    pulse-border 2s ease-in-out infinite;
}

@keyframes spin-border {
  from {
    transform: rotate(0deg);
  }
  to {
    transform: rotate(360deg);
  }
}

@keyframes pulse-border {
  0%,
  100% {
    opacity: 1;
    filter: blur(0px);
  }
  50% {
    opacity: 0.6;
    filter: blur(1.5px);
  }
}

.circle-robot-inner {
  width: 100%;
  height: 100%;
  border-radius: 50%;
  background-color: #202020;
  overflow: hidden;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-direction: column;
}
.circle-robot-inner img {
  width: 100%;
  height: 100%;
  object-fit: contain;
  padding: 20px;
}

/* .gif-avatar {
  width: 100%;
  height: 100%;
  position: relative;
  z-index: 10;
  max-width: 176px;
  margin: 0 auto;
  padding: 20px;
}
@media (min-width: 992px) {
  .gif-avatar {
    height: auto;
    padding: 0px;
    position: absolute;
    object-fit: contain;
    top: 42px;
    left: -127px;
  }
} */

.ai-chat-card {
  position: relative;
  background: transparent;
  width: 100%;
  border: none;
  border-radius: 16px;
  margin-left: 123px;
  width: calc(100% - 123px);
  filter: drop-shadow(0px 12px 48px #64879e2a);
}

.ai-chat-card::before {
  content: '';
  position: absolute;
  inset: 0;
  z-index: 1;
  border-radius: 4px 24px 24px 4px;
  background: #ffffff;
  -webkit-mask-image: radial-gradient(circle at -37px 135px, transparent 114px, #ffffff 71px);
  mask-image: radial-gradient(circle at -36px 135px, transparent 114px, #ffffff 71px);
}

.card-content-wrapper {
  position: relative;
  z-index: 5;
  padding: 40px 40px 40px 150px;
}

.search-container {
  display: flex;
  gap: 10px;
  max-width: 600px;
}

.search-container .form-control {
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  padding: 12px 16px;
}

.search-container .btn-primary {
  background-color: #00a3e0;
  border: none;
  border-radius: 8px;
  padding: 0 24px;
  font-weight: 600;
  white-space: nowrap;
}

.card-body-custom {
  max-height: 350px;
  overflow-y: auto;
}

.carousel-step-icon {
  width: 70px;
  height: 70px;
  object-fit: contain;
}

@media (max-width: 991.98px) {
  .ai-chat-card {
    margin-left: 0;
    width: 100%;
  }

  .ai-chat-card::before {
    background: #ffffff;
    -webkit-mask-image: none;
    mask-image: none;
    border-radius: 16px;
    box-shadow: 0px 12px 48px #64879e2a;
    filter: none;
  }

  .card-content-wrapper {
    padding: 20px 30px;
    text-align: center;
  }
  .search-container {
    flex-direction: column;
  }

  .search-container .btn-primary {
    width: 100%;
    padding: 12px;
  }
}
.blue-form {
  position: absolute;
  z-index: 1;
  right: 0px;
  bottom: 0px;
}

.form-control {
  padding-left: 50px;
}
.stars {
  position: absolute;
  width: 40px;
  left: 8px;
  top: 5px;
}
</style>
