<template>
  <div class="learn-section container-lg p-se-20-px" id="learn-more">
    <div class="row align-items-center">
      <div class="col-lg-4 text-center text-lg-start mb-4 mb-lg-0">
        <RichTextComponent
          v-if="dataSquidex[1]?.textContent"
          :text="dataSquidex[1]?.textContent"
        ></RichTextComponent>
        <LoaderTextComponent v-else></LoaderTextComponent>
        <a
          :href="dataSquidex[0]?.link"
          target="_blank"
          class="btn btn-primary d-inline-flex mt-4 px-5"
          type="button"
        >
          {{ dataSquidex[0]?.name }}
        </a>
      </div>
      <div class="col-1 d-none d-lg-block"></div>
      <div class="col">
        <img :src="dataSquidex[2]?.simpleImage" alt="Learn more" class="w-100" />
      </div>
    </div>
  </div>
</template>
<script>
import RichTextComponent from '@/components/RichTextComponent.vue'
import LoaderTextComponent from '@/components/Loaders/LoaderTextComponent.vue'
export default {
  name: '',
  props: {
    dataSquidex: {
      type: Object,
      default: {},
    },
  },
  components: {
    RichTextComponent,
    LoaderTextComponent,
  },
  data() {
    return {}
  },
}
</script>
<style scoped>
.learn-section {
  padding-top: 190px;
}

.carousel-overflow {
  border-top-right-radius: 24px;
  overflow: hidden;
  position: relative;
}

@media (min-width: 1200px) {
  .learn-section {
    padding-top: 84px;
  }
}
</style>
