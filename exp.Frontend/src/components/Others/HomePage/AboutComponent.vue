<template>
  <div class="about-section container-lg p-se-20-px" id="about">
    <!-- {{ dataSquidex[1] }} -->
    <div class="row">
      <div class="col-12 col-lg-5 p-se-20-px">
        <RichTextComponent v-if="dataSquidex[0]?.textContent" :text="dataSquidex[0]?.textContent"></RichTextComponent>
        <LoaderTextComponent v-else></LoaderTextComponent>
      </div>
      <div class="d-none d-lg-block col-lg-7 carousel-overflow pe-0">
        <AboutCarouselComponent :items="dataSquidex[1]?.items"></AboutCarouselComponent>
      </div>
    </div>
  </div>
</template>
<script>
import AboutCarouselComponent from './AboutCarouselComponent.vue'
import RichTextComponent from '@/components/RichTextComponent.vue'
import LoaderTextComponent from '@/components/Loaders/LoaderTextComponent.vue';
export default {
  name: '',
  props: {
    dataSquidex: {
      type: Object,
      default: {},
    },
  },
  components: {
    AboutCarouselComponent,
    RichTextComponent,
    LoaderTextComponent
  },
  data() {
    return {}
  },
}
</script>
<style scoped>
.about-section {
  padding-top: 190px;
}


.carousel-overflow {
  border-top-right-radius: 24px;
  overflow: hidden;
  position: relative;
}



@media (min-width: 1200px) {
  .about-section {
    padding-top: 84px;
  }
}
</style>
