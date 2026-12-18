<template>
  <div class="partners-section">
    <!-- {{ dataSquidex }} -->
    <RichTextComponent v-if="dataSquidex[0]?.text?.textContent" class="text-center" :text="dataSquidex[0]?.text?.textContent"></RichTextComponent>

    <Carousel v-if="dataSquidex[0]?.items"
      :autoplay="2000"
      :wrap-around="true"
      v-bind="settings"
      :breakpoints="breakpoints"
      class="carousel-partners"
      ref="myCarousel2"
    >
      <Slide v-for="(item, index) in dataSquidex[0]?.items" :key="index">
        <a class="img-container" :href="item?.data?.link" target="_blank">
          <img class="img-carousel-partners" :src="item?.data?.itemImage" alt=""
        /></a>
      </Slide>
    </Carousel>
    <LoaderCardPartnersComponent v-else></LoaderCardPartnersComponent>
  </div>
</template>
<script>
import 'vue3-carousel/dist/carousel.css'
import { Carousel, Slide, Pagination, Navigation } from 'vue3-carousel'
import RichTextComponent from '@/components/RichTextComponent.vue'
import LoaderCardPartnersComponent from '../loaders/LoaderCardPartnersComponent.vue';

export default {
  name: '',
  components: {
    Carousel,
    Slide,
    Pagination,
    Navigation,
    RichTextComponent,
    LoaderCardPartnersComponent
  },
  props: {
    dataSquidex: {
      type: Object,
      default: {},
    },
  },
  data() {
    return {
      breakpoints: {
        500: {
          itemsToShow: 2,
          snapAlign: 'center',
        },
        990: {
          itemsToShow: 3,
          snapAlign: 'center',
        },
        1600: {
          itemsToShow: 4,
          snapAlign: 'start',
        },
        1700: {
          itemsToShow: 6,
          snapAlign: 'start',
        },
      },
      settings: {
        itemsToShow: 1,
        snapAlign: 'center',
      },
      indexSlide: 0,
      indexEvent: 0,
    }
  },
}
</script>
<style scoped>
.partners-section {
  margin-top: 95px;
  padding-bottom: 50px;
}

.img-container {
  height: 168px;
  width: 100%;
  background-color: #fff;
  margin: 0px 16px;
  padding: 16px 24px;
  border-radius: 16px;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: all 0.3s;
}

.img-container:hover {
  box-shadow: -6px 10px 29px -1px #44515a29;
}

.img-carousel-partners {
  width: 100%;
  max-width: 70%;
  max-height: 100px;
  object-fit: contain;
}

@media (min-width: 768px) {
  .partners-section {
    margin-top: 120px;
    padding-bottom: 120px;
  }
}
</style>
