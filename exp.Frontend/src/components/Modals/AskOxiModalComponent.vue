<template>
  <div
    class="modal fade"
    id="askOxiModal"
    tabindex="-1"
    aria-labelledby="askOxiModalLabel"
    aria-hidden="true"
  >
    <div class="modal-dialog modal-dialog-centered">
      <div class="modal-content">
        <img class="gif" src="@/assets/images/modal-gif.gif" alt="" />

        <div class="modal-header pb-0 p-md-5">
          <button
            type="button"
            class="btn-close"
            data-bs-dismiss="modal"
            aria-label="Close"
          ></button>
          <div class="card border-light-subtle shadow-sm w-100" style="margin-top: 40px">
            <div class="card-body text-align-start px-2 px-md-5">
              <h4 class="mb-2 text-muted">
                {{ preparedOxi.IntroductionText || introductionText }}
              </h4>
              <h5 class="fw-bold">
                {{ preparedOxi.Title }}
                <template v-if="preparedOxi.Description">- {{ preparedOxi.Description }}</template>
              </h5>
            </div>
          </div>
        </div>

        <div class="modal-body px-3 px-md-5 bg-white">
          <div
            class="row align-items-center opacity-75 text-center text-md-start"
            v-if="isThinking"
          >
            <div class="col-12 col-md-auto opacity-75">
              <img
                :src="currentThinkingItem?.iconImage"
                alt="Computer man"
                style="max-width: 100px"
                class="w-100"
              />
            </div>
            <div class="col-12 col-md">
              <h3 class="mb-2 fw-700">{{ currentThinkingItem?.label }}</h3>
              <p>{{ currentThinkingItem?.description }}</p>
            </div>
          </div>
          <div class="ai-generated-content" v-html="response"></div>
        </div>
        <div class="modal-footer bg-white border-0 d-none d-md-block">
          <div class="container-stars text-center">
            <img v-if="isLoading" width="70" src="@/assets/images/ai-icon-hover.gif" alt="" />
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getOxyQuery } from '@/graphs/oxyGraph'
import oxiStore from '@/store/oxi'
import oxiUtils from '@/utils/oxi-ai/oxiUtils'

export default {
  name: 'AskOxiModal',

  data() {
    return {
      prompt: '',
      response: '',
      isLoading: false,
      chunkQueue: [],
      isTyping: false,
      isThinking: false,
      introductionText: '',
      //specific in this carousel
      thinkingCarouselItems: [],
      dataSquidex: {},
      intervalId: null,
      currentIndex: 0,
    }
  },
  computed: {
    preparedOxi() {
      return oxiStore.state.prepareOxi
    },
    currentThinkingItem() {
      return this.thinkingCarouselItems[this.currentIndex] || null
    },
  },
  watch: {
    'preparedOxi.Date': {
      async handler(value) {
        if (this.preparedOxi.Title) {
          await this.openModal()
        }
      },
      deep: true,
      immediate: true,
    },
  },
  methods: {
    async openModal() {
      this.prompt = `${this.preparedOxi.Prompt} ${this.dataSquidex.formattingRules}`
      $('#askOxiModal').modal('show')
      await this.startGeneration()
    },
    listenForModalClose() {
      const modal = document.getElementById('askOxiModal')
      if (!modal) return
      modal.addEventListener('hidden.bs.modal', () => {
        this.stopGeneration()
        this.clearResponse()
      })
    },

    async startGeneration() {
      this.clearResponse()
      this.isLoading = true
      this.isThinking = true
      this.startThinkingCarousel()

      await oxiUtils.Generate(this.prompt, (message) => {
        if (message.done) {
          this.waitForQueueThenStop()
          return
        }

        if (this.isValidChunk(message.text)) {
          this.isThinking = false
          this.stopThinkingCarousel()
          this.chunkQueue.push(message.text)
          this.processQueue()
        }
      })
    },
    stopGeneration() {
      oxiUtils.Abort()
    },

    async processQueue() {
      if (this.isTyping) return
      this.isTyping = true

      let charBuffer = ''
      let insideTag = false
      let charsSinceLastScroll = 0

      while (this.chunkQueue.length > 0 || charBuffer.length > 0) {
        if (charBuffer.length === 0) {
          charBuffer = this.chunkQueue.shift()
        }

        const char = charBuffer[0]
        charBuffer = charBuffer.substring(1)
        this.response += char

        if (char === '<') insideTag = true
        else if (char === '>') insideTag = false

        charsSinceLastScroll++
        if (charsSinceLastScroll % 10 === 0 || (!insideTag && charBuffer.length === 0)) {
          //this.scrollToBottom()
        }

        if (!insideTag) {
          await this.sleep(1)
        }
      }

      this.isTyping = false
    },
    waitForQueueThenStop() {
      const interval = setInterval(() => {
        if (!this.isTyping && this.chunkQueue.length === 0) {
          clearInterval(interval)
          this.isLoading = false
          this.stopGeneration()
        }
      }, 50)
    },

    clearResponse() {
      this.response = ''
      this.chunkQueue = []
      this.isTyping = false
      this.stopThinkingCarousel()
    },
    isValidChunk(text) {
      if (!text) return false
      const ignored = ['```html', '```', 'html']
      return !ignored.includes(text)
    },
    scrollToBottom() {
      this.$nextTick(() => {
        const body = this.$el.querySelector('.modal-body')
        if (body) body.scrollTop = body.scrollHeight
      })
    },
    sleep(ms) {
      return new Promise((resolve) => setTimeout(resolve, ms))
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
          this.thinkingCarouselItems = this.dataSquidex?.items.map((item) => item.data)
          this.introductionText = this.dataSquidex.helloMessage
        })
        .catch((error) => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },

    startThinkingCarousel() {
      if (this.intervalId) return
      this.intervalId = setInterval(() => {
        this.currentIndex = (this.currentIndex + 1) % this.thinkingCarouselItems.length
      }, 5000)
    },
    stopThinkingCarousel() {
      clearInterval(this.intervalId)
      this.intervalId = null
    },
  },

  mounted() {
    this.listenForModalClose()
  },
  created() {
    this.GetHomeDataSquidex()
  },
}
</script>
<style>
.ai-generated-content {
  pointer-events: none !important;
}
/* .ai-generated-content #text {
  color: red;
} */
.ai-generated-content h1 {
  font-size: 1.7rem !important;
  font-weight: 500;
  margin-bottom: 15px;
}
.ai-generated-content h2 {
  font-size: 1.5rem !important;
  font-weight: 500;
  margin-bottom: 13px;
}
.ai-generated-content h3 {
  font-size: 1.3rem !important;
  font-weight: 500;
  margin-bottom: 11px;
}
.ai-generated-content h4 {
  font-size: 1.1rem !important;
  font-weight: 500;
  margin-bottom: 8px;
}
.ai-generated-content h5 {
  font-size: 1rem !important;
  font-weight: 500;
  margin: 5px 0px;
}
.ai-generated-content h6 {
  font-size: 0.9rem !important;
  font-weight: 500;
  margin-bottom: 3px;
}

.ai-generated-content a {
  color: white !important;
  text-decoration: none;
  font-style: italic;
}
</style>

<style scoped>
.container-stars {
  height: 70px;
  margin: 0px;
}

/* ── Layout ── */
.modal-dialog {
  max-width: 900px;
  height: auto;
}

.modal-content {
  border: none;
  padding: 15px;
  border-radius: 12px;
  background: transparent;
  position: relative;
  height: 97vh;
}

.modal-content::before {
  content: '';
  position: absolute;
  inset: 0;
  border-radius: 12px;
  padding: 1px;
  background: linear-gradient(
    116.81deg,
    #ffffff 0%,
    rgba(255, 255, 255, 0.1) 19.23%,
    rgba(255, 255, 255, 0.7) 38.94%,
    rgba(255, 255, 255, 0.15) 60.58%,
    rgba(255, 255, 255, 0.75) 83.17%,
    rgba(255, 255, 255, 0.1) 100%
  );
  mask:
    linear-gradient(#000 0 0) content-box,
    linear-gradient(#000 0 0);
  mask-composite: exclude;
}

/* ── Header ── */
.modal-header {
  border-bottom: 0;
  background-color: #ffffff;
  display: flex;
  flex-direction: column;
  text-align: center;
}

.card-body {
  background: linear-gradient(180deg, #e0f2fe 0%, #ffffff 27.4%);
}

.gif {
  position: absolute;
  z-index: 2;
  width: 100px;
  top: -28px;
  left: 50%;
  transform: translateX(-50%);
}

.btn-close {
  position: absolute;
  right: 33px;
  top: 35px;
}

/* ── Body ── */
.modal-body {
  overflow-y: auto;
  max-height: 100vh;
}

.modal-footer {
  padding: 0;
  border-top: 1px solid var(--neutral-200);
}

@keyframes blink {
  50% {
    opacity: 0;
  }
}

/* ── Responsive ── */
@media (min-width: 768px) {
  .modal-content {
    padding: 24px;
    height: auto;
  }
  .modal-body {
    overflow: auto;
    max-height: 40vh;
  }
  .modal-header {
    background-color: transparent;
    background-image: url('@/assets/images/ai-modal-header.png');
    background-size: cover;
  }
  .gif {
    width: 172px;
    top: -71px;
  }
  .btn-close {
    right: 47px;
    top: 47px;
  }
}
</style>
