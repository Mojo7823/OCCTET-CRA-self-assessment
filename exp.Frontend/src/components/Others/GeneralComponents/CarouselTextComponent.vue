<template>
  <div class="custom-carousel-wrapper ps-3 p-md-0">
    <Carousel
      ref="carouselRef"
      :items-to-show="1"
      :wrap-around="true"
      @slide-start="HandleSlideChange"
    >
      <!-- :autoplay="2000" -->
      <!-- Header: paginare stânga + navigație dreapta -->

      <template #addons>
        <div class="carousel-header">
          <Pagination />

          <div class="carousel-nav me-md-4">
            <Navigation>
              <template #prev>
                <span><img src="@/assets/images/arrow-left.png" alt="" /></span>
              </template>

              <template #next>
                <span><img src="@/assets/images/arret-right.png" alt="" /></span>
              </template>
            </Navigation>
          </div>
        </div>
      </template>

      <Slide v-for="(slide, index) in dataSquidex">
        <!-- <div>{{slide?.content}}</div> -->
        <div style="width: 100%" class="inner">
          <div v-for="(item, index) in slide?.content">
            <RichTextComponent
              v-if="item?.__typename == 'RichtextComponent'"
              :text="item?.textContent"
            ></RichTextComponent>

            <!-- <div>
              <RichTextComponentForCarousel
                v-if="item?.__typename == 'RichtextComponent'"
                :text="item?.textContent"
              ></RichTextComponentForCarousel>
            </div> -->

            <!-- {{ item?.textContent }} -->

            <!-- <RichTextComponent
              v-if="item?.__typename == 'RichtextComponent'"
              :text="item?.textContent"
            ></RichTextComponent> -->
            <div v-if="item?.__typename == 'RowRichtextComponentComponent'">
              <div class="row m-0 mb-4" v-for="(row, index) in item?.cols">
                <div class="col-12 px-0 mb-2">
                  <RichTextComponent :text="row?.col1?.textContent"></RichTextComponent>
                </div>
                <div class="col-12 px-0">
                  <RichTextComponent :text="row?.col2?.textContent"></RichTextComponent>
                </div>
                <img src="@/assets/images/bar.png" alt="" />
              </div>
            </div>
          </div>
          <img class="w-100 blur" src="@/assets/images/blur-carousel.png" alt="" />
        </div>
      </Slide>
    </Carousel>
  </div>
</template>

<script>
import { Carousel, Slide, Pagination, Navigation } from 'vue3-carousel'
import 'vue3-carousel/dist/carousel.css'
import RichTextComponent from '@/components/RichTextComponent.vue'

export default {
  name: 'StepCarousel',
  components: { Carousel, Slide, Pagination, Navigation, RichTextComponent },
  props: {
    dataSquidex: null,
  },
  data() {
    return {}
  },
  watch: {},
  methods: {
    HandleSlideChange() {
      const scrollContainers = this.$el.querySelectorAll('.inner')
      scrollContainers.forEach((container) => {
        container.scrollTop = 0
      })
    },
  },
}
</script>

<style scoped>
:deep(.carousel__pagination-button) {
  width: 8px;
  height: 8px;
  border-radius: 4px;
  background: #d0d0d0;
  border: none;
  padding: 0;
  cursor: pointer;
  transition: all 0.3s;
}
:deep(.carousel__pagination-button--active) {
  width: 50px;
  background: #3b82f6;
}

/* RESET pentru addons */
:deep(.carousel__pagination),
:deep(.carousel__prev),
:deep(.carousel__next) {
  position: static !important;
  transform: none !important;
  inset: unset !important;
}

/* butoane */
.carousel-nav :deep(.carousel__prev),
.carousel-nav :deep(.carousel__next) {
  width: 40px;
  height: 40px;

  background: white;
  color: #111;
}

:deep(.carousel-header) {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 14px;
  margin-top: 20px;
}
:deep(.carousel-nav) {
  display: flex;
  flex-direction: row;
  align-items: center;
  gap: 12px;
}

:deep(.carousel) {
  display: flex;
  flex-direction: column;
}

:deep(.carousel__viewport) {
  order: 2;
}

:deep(.carousel__addons) {
  order: 1;
}

:deep(.carousel__slide) {
  align-items: flex-start !important;
  justify-content: flex-start !important;
}

:deep(.carousel__slide--next) {
  visibility: hidden;
}
.inner {
  max-height: 400px;
  overflow-y: auto;
  padding-right: 8px;
}

/* scrollbar mai subțire */
::-webkit-scrollbar {
  width: 6px; /* vertical */
  height: 6px; /* orizontal */
}

::-webkit-scrollbar-thumb {
  background: #bbbbbb;
  border-radius: 10px;
}
@media (min-width: 768px) {
  :deep(.carousel-header) {
    margin-bottom: 32px;
    margin-top: 40px;
  }
  .inner {
    padding-right: 30px;
  }
}
.blur {
  width: auto;
  position: absolute;
  bottom: 0px;
}
</style>
