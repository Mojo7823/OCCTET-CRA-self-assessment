<template>
  <div
    class="modal fade"
    id="seeToolModal"
    tabindex="-1"
    aria-labelledby="exampleModalLabel"
    aria-hidden="true"
  >
    <div class="modal-dialog modal-dialog-centered">
      <div class="modal-content">
        <div class="modal-header">
          <img
            class="img-card"
            :src="$utils.ShowDynamicImage(cardInfo?.toolImage, 'tool-default-image')"
            alt=""
          />
          <button
            type="button"
            class="btn-close"
            data-bs-dismiss="modal"
            aria-label="Close"
          ></button>
        </div>
        <div class="modal-body">
          <h2 class="mt-4 fw-600 roboto-cond mb-4">{{ cardInfo?.title }}</h2>
          <p class="color-N-700 mb-4">{{ cardInfo?.description }}</p>
          <div class="d-flex gap-2 flex-wrap mb-4">
            <div class="pink-tag" v-for="(tag, index) in cardInfo?.tags" :key="'pink-' + index">
              {{ tag?.data?.tag }}
            </div>
          </div>

          <h6 class="fw-600 mb-3">{{ cardCategory1text }}</h6>

          <div class="d-flex gap-2 flex-wrap mb-4">
            <div
              class="check-tag"
              v-for="(tag, index) in cardInfo?.functionalities"
              :key="'check-' + index"
            >
              {{ tag?.data?.tag }}
            </div>
          </div>

          <h6 class="fw-600 mb-3">{{ useCasesText }}</h6>

          <h6 class="color-N-700 use-cases-text-container mb-4">
            {{ cardInfo?.useCases }}
          </h6>

          <div class="separator mb-4"></div>
          <!-- {{ cardInfo?.textContent }} -->
          <div class="wrapper" ref="wrapper">
            <RichTextComponent :text="cardInfo?.textContent?.html"></RichTextComponent>
            <h6 v-if="cardInfo?.links?.length>0" class="fw-600 mb-3">Links:</h6>
            <div v-for="(link, index) in cardInfo?.links">
              <p v-if="link.link">
                {{ link.name }}: <a :href="link.link">{{ link.link }}</a>
              </p>
              <p v-else>{{ link.name }}</p>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import RichTextComponent from '../RichTextComponent.vue'
export default {
  name: 'seeToolModal',
  components: {
    RichTextComponent,
  },
  props: {
    cardBtn: null,
    cardCategory1text: null,
    useCasesText: null,
    cardInfo: {
      default() {
        return {
          toolImage: null,
          title: null,
          description: null,
          tags: [],
          functionalities: [],
          useCases: null,
        }
      },
    },
  },
  data() {
    return {}
  },
  methods: {
    ScrollToTopModal() {
      const el = this.$refs.wrapper
      if (el) {
        el.scrollTop = 0
      }
    },
    HandleCloseModal() {
      let modal = document.getElementById('seeToolModal')
      if (modal) {
        let app = this
        modal.addEventListener('hide.bs.modal', () => {
          app.ScrollToTopModal()
        })
      }
    },
  },

  mounted() {
    this.HandleCloseModal()
  },
}
</script>
<style scoped>
.img-card {
  width: 100%;
  height: 50px;
  object-fit: contain;
  object-position: left center;
}
:deep(.richtext) p {
  font-size: 15px;
}
.separator {
  height: 1px;
  width: 100%;
  background-color: var(--neutral-100);
}

.modal-dialog {
  max-width: 1000px;
}
.modal-content {
  border: none;
  padding: 24px;
  border-radius: 12px;
}
.modal-header {
  padding: 0px;
  border-bottom: 0px;
}
.modal-body {
  padding: 0px;
  padding-bottom: 24px;
}

.modal-footer {
  padding-top: 24px;
}
.modal-title {
  font-size: 24px;
  color: var(--neutral-900);
  font-weight: 600 !important;
  text-align: center;
  font-family: 'Roboto';
}

:deep(hr) {
  margin: 24px 0px;
  color: var(--neutral-100);
}
:deep(h5) {
  color: var(--neutral-700);
}
.wrapper {
  max-height: 350px;
  overflow-y: auto;
}
</style>
