<template>
  <div
    ref="cardRef"
    class="flip-card mb-3 mb-xxl-0"
    @pointerenter="onPointerEnter"
    @pointerleave="onPointerLeave"
  >
    <div class="flip-card-inner" :class="{ flipped: isFlipped }">
      <div class="flip-card-front">
        <slot name="front">
          <div class="card-body">
            <div>
              <h5 class="card-title mb-2 mb-md-4">
                {{ item.Name }}
              </h5>

              <p
                class="card-text"
                :title="
                  (item.Description || '').length > 300
                    ? item.Description
                    : ''
                "
              >
                {{ $utils.TextLimiter(item.Description || '', 300) }}
              </p>
            </div>

            <div>
              <span class="green mt-4 mb-40-px">
                {{
                  item.IsPublic
                    ? messages?.startLabel
                    : messages?.registerLabel
                }}
              </span>

              <button
                v-if="!item.IsPublic"
                class="btn btn-secondary w-100"
                type="button"
                @click="GoToRegister"
              >
                {{ messages?.registerButton }}
              </button>

              <button
                v-else
                class="btn btn-secondary w-100"
                type="button"
                @click="StartSurvey(item.Name)"
              >
                {{ messages?.startButton }}
              </button>
            </div>
          </div>
        </slot>
      </div>

      <div class="flip-card-back">
        <slot name="back">
          <img
            class="corner-left"
            src="@/assets/images/white-card-left-corner.png"
            alt=""
          />

          <div class="card-body">
            <div>
              <h5 class="card-title mb-2 mb-md-4">
                {{ item.FlipTitle }}
              </h5>

              <p
                class="card-text"
                :title="(item.Flip || '').length > 300 ? item.Flip : ''"
              >
                {{ $utils.TextLimiter(item.Flip || '', 300) }}
              </p>
            </div>

            <div>
              <span class="green mt-4 mb-40-px">
                {{
                  item.IsPublic
                    ? messages?.startLabel
                    : messages?.registerLabel
                }}
              </span>

              <button
                v-if="!item.IsPublic"
                class="btn btn-secondary w-100"
                type="button"
                @click="GoToRegister"
              >
                {{ messages?.registerButton }}
              </button>

              <button
                v-else
                class="btn btn-secondary w-100"
                type="button"
                @click="StartSurvey(item.Name)"
              >
                {{ messages?.startButton }}
              </button>
            </div>
          </div>
        </slot>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'FlipCard',

  props: {
    item: {
      type: Object,
      default: () => ({}),
    },
    messages: {
      type: Object,
      default: () => ({}),
    },
    surveyVersionId: {
      type: [String, Number],
      default: null,
    },
  },

  data() {
    return {
      isFlipped: false,
      viewportFlipDone: false,
      pointerInside: false,
      supportsHover: false,

      hoverTimeout: null,
      viewportFlipTimeout: null,
      viewportResetTimeout: null,
      observer: null,
    }
  },

  mounted() {
    this.supportsHover = window.matchMedia(
      '(hover: hover) and (pointer: fine)',
    ).matches

    const prefersReducedMotion = window.matchMedia(
      '(prefers-reduced-motion: reduce)',
    ).matches

    if (
      prefersReducedMotion ||
      !('IntersectionObserver' in window) ||
      !this.$refs.cardRef
    ) {
      return
    }

    this.observer = new IntersectionObserver(
      (entries) => {
        const entry = entries[0]

        if (!entry?.isIntersecting || this.viewportFlipDone) {
          return
        }

        this.viewportFlipDone = true
        this.startViewportAnimation()
        this.observer?.disconnect()
      },
      {
        threshold: 0.6,
      },
    )

    this.observer.observe(this.$refs.cardRef)
  },

  beforeUnmount() {
    this.cleanup()
  },

  methods: {
    startViewportAnimation() {
      this.clearViewportTimers()

      this.viewportFlipTimeout = window.setTimeout(() => {
        if (!this.pointerInside) {
          this.isFlipped = true
        }
      }, 400)

      this.viewportResetTimeout = window.setTimeout(() => {
        if (!this.pointerInside) {
          this.isFlipped = false
        }
      }, 1600)
    },

    onPointerEnter(event) {
      if (!this.supportsHover || event.pointerType === 'touch') {
        return
      }

      this.pointerInside = true
      this.clearViewportTimers()
      clearTimeout(this.hoverTimeout)

      this.isFlipped = true
    },

    onPointerLeave(event) {
      if (!this.supportsHover || event.pointerType === 'touch') {
        return
      }

      this.pointerInside = false
      clearTimeout(this.hoverTimeout)

      this.hoverTimeout = window.setTimeout(() => {
        this.isFlipped = false
      }, 300)
    },

    clearViewportTimers() {
      clearTimeout(this.viewportFlipTimeout)
      clearTimeout(this.viewportResetTimeout)

      this.viewportFlipTimeout = null
      this.viewportResetTimeout = null
    },

    cleanup() {
      this.observer?.disconnect()
      this.observer = null

      clearTimeout(this.hoverTimeout)
      this.clearViewportTimers()
    },

    GoToRegister() {
      this.$router.push('/#register')
    },

    StartSurvey(name) {
      const storedSurveyId = localStorage.getItem('surveyId')

      if (storedSurveyId) {
        let surveyId = storedSurveyId

        try {
          surveyId = JSON.parse(storedSurveyId)
        } catch {
          // Keep the original value when it is not JSON.
        }

        this.openSurvey(surveyId, name)
        return
      }

      this.$axios
        .post(`/api/Survey/startPublicSurvey/${this.surveyVersionId}`)
        .then((response) => {
          const surveyId = response.data

          localStorage.setItem('surveyId', JSON.stringify(surveyId))
          this.openSurvey(surveyId, name)
        })
        .catch(() => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },

    openSurvey(surveyId, surveyName) {
      this.$router.push({
        name: 'first-survey',
        params: {
          surveyId,
          surveyName,
        },
      })
    },
  },
}
</script>


<style scoped>
.flip-card {
  height: 100%;
  position: relative;
  width: 100%;
  min-height: 482px;
  border: none;
  border-radius: 16px;

  perspective: 1200px;
  -webkit-perspective: 1200px;
}

.flip-card-inner {
  height: 100%;
  position: relative;
  display: grid;
  width: 100%;
  min-height: inherit;

  transform: rotateY(0deg);
  -webkit-transform: rotateY(0deg);

  transform-style: preserve-3d;
  -webkit-transform-style: preserve-3d;

  transition: transform 0.7s cubic-bezier(0.4, 0.2, 0.2, 1);
  -webkit-transition: -webkit-transform 0.7s
    cubic-bezier(0.4, 0.2, 0.2, 1);

  will-change: transform;
}

.flip-card-inner.flipped {
  transform: rotateY(180deg);
  -webkit-transform: rotateY(180deg);
}

.flip-card-front,
.flip-card-back {
  position: relative;
  grid-area: 1 / 1;
  width: 100%;
  min-width: 0;
  min-height: 100%;

  display: flex;
  flex-direction: column;
  padding: 16px;
  overflow: hidden;

  border-radius: 16px;
  background: #fff;

  backface-visibility: hidden;
  -webkit-backface-visibility: hidden;

  transform-style: preserve-3d;
  -webkit-transform-style: preserve-3d;
}

.flip-card-front {
  z-index: 2;
  pointer-events: auto;

  transform: rotateY(0deg) translateZ(1px);
  -webkit-transform: rotateY(0deg) translateZ(1px);
}

.flip-card-back {
  z-index: 1;
  pointer-events: none;

  transform: rotateY(180deg) translateZ(1px);
  -webkit-transform: rotateY(180deg) translateZ(1px);
}

.flip-card-inner.flipped .flip-card-front {
  pointer-events: none;
}

.flip-card-inner.flipped .flip-card-back {
  pointer-events: auto;
}

.card-body {
  position: relative;
  z-index: 1;

  display: flex;
  flex: 1;
  flex-direction: column;
  justify-content: space-between;

  height: 100%;
}

.card-title {
  font-size: 28px;
  font-weight: 600 !important;
  color: var(--neutral-900);
}

.card-text {
  font-size: 18px;
  color: var(--neutral-700);
}

.corner-left {
  position: absolute;
  top: 0;
  left: 0;
  pointer-events: none;
}

.mb-40-px {
  display: block;
  margin-bottom: 16px;
}

@media (min-width: 768px) {
  .flip-card-front,
  .flip-card-back {
    padding: 32px;
  }

  .mb-40-px {
    margin-bottom: 40px;
  }
}

@media (prefers-reduced-motion: reduce) {
  .flip-card-inner {
    transition: none;
    -webkit-transition: none;
  }
}
</style>
