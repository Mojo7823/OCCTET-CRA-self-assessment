<template>
  <div class="card h-100">
    <div class="card-body d-flex flex-column justify-content-between">
      <div>
        <div class="d-flex justify-content-between">
          <img class="img-card mb-4" :src="$utils.ShowDynamicImage(cardInfo?.toolImage, 'tool-default-image')" alt="" />
          <a v-if="cardInfo?.mainLink?.link" target="_blank" :href="cardInfo?.mainLink?.link">
            <img class="link" src="@/assets/images/anchor-icon.png" alt=""
          /></a>
        </div>

        <h4 class="fw-600 mb-12-px card-title">{{ cardInfo?.title }}</h4>
        <p class="card-text mb-4">
          {{ cardInfo?.description }}
        </p>

        <div class="tags-wrapper mb-4">
          <div class="d-flex gap-2 flex-wrap dynamic-tags-container" ref="pinkTagsContainer">
            <div class="pink-tag" v-for="(tag, index) in cardInfo?.tags" :key="'pink-' + index">
              {{ tag?.data?.tag }}
            </div>
          </div>
          <span v-if="hiddenPinkTagsCount > 0" class="plus-counter">
            +{{ hiddenPinkTagsCount }} {{ hiddenPinkTagsCount > 0 ? 'tags' : 'tag' }}
          </span>
        </div>

        <h6 class="fw-600 mb-3">{{ cardCategory1text }}</h6>

        <div class="tags-wrapper mb-4">
          <div class="d-flex gap-2 flex-wrap dynamic-tags-container" ref="checkTagsContainer">
            <div
              class="check-tag"
              v-for="(tag, index) in cardInfo?.functionalities"
              :key="'check-' + index"
            >
              {{ tag?.data?.tag }}
            </div>
          </div>
          <span v-if="hiddenCheckTagsCount > 0" class="plus-counter align-self-baseline">
            +{{ hiddenCheckTagsCount }} {{ hiddenCheckTagsCount > 0 ? 'keys' : 'key' }}
          </span>
        </div>
      </div>

      <div>
        <hr class="mb-4" />

        <div class="row align-items-center">
          <div class="col-12 col-md-6"></div>

          <div class="col-12 col-md d-flex justify-content-md-end">
            <button class="btn btn-secondary btn-md px-4" @click="$emit('seeTool')">
              {{ cardBtn }}
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'ToolCard',
  emits: ['seeTool'],
  props: {
    cardBtn: null,
    cardCategory1text: null,
    cardInfo: {
      default() {
        return {
          toolImage: null,
          title: null,
          description: null,
          tags: [],
          collapses: [],
        }
      },
    },
  },
  data() {
    return {
      hiddenPinkTagsCount: 0,
      hiddenCheckTagsCount: 0,
      resizeObserver: null,
    }
  },
  methods: {
    CalculateHiddenTags() {
      this.hiddenPinkTagsCount = this.GetHiddenCount(this.$refs.pinkTagsContainer)
      this.hiddenCheckTagsCount = this.GetHiddenCount(this.$refs.checkTagsContainer)
    },
    GetHiddenCount(container) {
      if (!container) return 0

      const tags = container.children
      if (tags.length === 0) return 0
      const firstTagTop = tags[0].offsetTop
      let hiddenCount = 0

      for (let i = 0; i < tags.length; i++) {
        if (tags[i].offsetTop > firstTagTop) {
          hiddenCount++
        }
      }
      return hiddenCount
    },
  },
  mounted() {
    this.resizeObserver = new ResizeObserver(() => {
      this.CalculateHiddenTags()
    })

    if (this.$refs.pinkTagsContainer) this.resizeObserver.observe(this.$refs.pinkTagsContainer)
    if (this.$refs.checkTagsContainer) this.resizeObserver.observe(this.$refs.checkTagsContainer)

    setTimeout(() => {
      this.CalculateHiddenTags()
    }, 150)
  },
  beforeUnmount() {
    if (this.resizeObserver) {
      this.resizeObserver.disconnect()
    }
  },
}
</script>

<style scoped>
.card {
  border: none;
  border-radius: 16px;
  box-shadow: 0px 12px 64px 0px #64879e29;
  padding: 24px;
}
.img-card {
  margin-top: -5px;
  width: auto;
  height: 40px;
  object-fit: contain;
  object-position: left center;
}

.card-text {
  font-size: 15px;
  color: var(--neutral-700);
  display: -webkit-box;
  -webkit-line-clamp: 3; 
  -webkit-box-orient: vertical;  
  overflow: hidden;
  text-overflow: ellipsis;
  word-break: break-word;
}

.tags-wrapper {
  display: flex;
  align-items: center;
  justify-content: flex-start;
  width: 100%;
}
.dynamic-tags-container {
  max-height: 34px;
  overflow: hidden;
  flex-grow: 1;
}

hr {
  border: none;
  height: 1px;
  background-color: var(--neutral-100);
}
.plus-counter {
  font-size: 15px;
  color: var(--neutral-700);
  padding-left: 6px;
  white-space: nowrap;
  flex-shrink: 0;
}

.link {
  width: 16px;
  height: 16px;
}
.card-title{
  display: -webkit-box;
  -webkit-line-clamp: 1; 
  -webkit-box-orient: vertical;  
  overflow: hidden;
  text-overflow: ellipsis;
  word-break: break-word; 
}
</style>