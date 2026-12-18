<template>
  <MenuComponent @scroll="ScrollToSection" @scroll-mobile="ScrollToSectionMobile"></MenuComponent>
  <SimpleHeroSectionComponent :dataSquidex="dataSquidex?.section1"></SimpleHeroSectionComponent>

  <div class="bg-light-2">
    <div class="container-lg mt-60-px position-relative p-se-20-px">
      <div class="timeline-wrapper d-none d-lg-block" v-if="dataSquidex?.section2[0]?.textContent">
        <svg class="timeline-svg" viewBox="0 0 1000 2000" xmlns="http://www.w3.org/2000/svg">
          <defs>
            <linearGradient id="moving-road-gradient" gradientUnits="userSpaceOnUse">
              <stop offset="0%" stop-color="#99C3DA" />
              <stop offset="50%" stop-color="#0168A3" />
              <stop offset="100%" stop-color="#99C3DA" />
            </linearGradient>
          </defs>
          <path
            :transform="`translate(${currentOffsetX}, ${currentOffsetY})`"
            class="timeline-path-bg"
            :d="currentDPath"
            stroke-dasharray="1 1"
          />

          <path
            :transform="`translate(${currentOffsetX}, ${currentOffsetY})`"
            ref="activePath"
            class="timeline-path-active"
            :d="currentDPath"
          />
          <path
            :transform="`translate(${currentOffsetX}, ${currentOffsetY})`"
            ref="pathHead"
            class="timeline-path-head"
            :d="currentDPath"
          />
          <foreignObject
            v-for="(node, index) in timelineNodes"
            :key="index"
            :x="node.x - 35"
            :y="node.y - 35"
            width="70"
            height="70"
            style="overflow: visible"
          >
            <div
              :class="[
                'timeline-node-html',
                { 'is-active': activeSectionIndex == node.triggerIndex },
              ]"
            >
              {{ index + 1 }}
            </div>
          </foreignObject>
        </svg>
      </div>
      <div class="row align-items-center">
        <div class="col-12 col-lg-6 text-center text-md-start" v-scroll-animate="'fade-up'">
          <RichTextComponent
            v-if="dataSquidex?.section2[0]?.textContent"
            :text="dataSquidex?.section2[0]?.textContent"
          ></RichTextComponent>
          <LoaderTextComponent v-else></LoaderTextComponent>
        </div>
        <div
          v-if="dataSquidex?.section2[1]?.items"
          class="col-12 col-lg-6"
          v-scroll-animate="'fade-up'"
        >
          <div
            class="d-flex flex-column align-items-center justify-content-center gap-3 gap-md-4 mt-2 mt-md-5 mt-md-0"
          >
            <CardWhiteSmallImgAndTitleComponent
              v-for="(item, index) in dataSquidex?.section2[1]?.items"
              :key="index"
              :img="item?.itemImage"
              :title="item?.title"
            ></CardWhiteSmallImgAndTitleComponent>
          </div>
        </div>
        <div class="col-12 col-lg-6" v-else>
          <LoaderTextCardSmallWhite></LoaderTextCardSmallWhite>
        </div>
      </div>
    </div>
    <div class="container-xl p-se-20-px">
      <div class="mt-140-px text-center">
        <BlueDiagramComponent
          @scroll="ScrollToSection"
          :dataSquidex="dataSquidex?.section3"
        ></BlueDiagramComponent>
      </div>
    </div>

    <div class="container-lg mt-160-px p-se-20-px">
      <div class="row justify-content-between" id="beforeStart">
        <div class="timeline-node-html is-active m-auto mb-5 d-lg-none">1</div>
        <div class="col-12 col-lg-6" v-scroll-animate="'fade-up'">
          <RichTextComponent
            v-if="dataSquidex?.section4[0]?.textContent"
            :text="dataSquidex?.section4[0]?.textContent"
          ></RichTextComponent>
          <LoaderTextComponent v-else></LoaderTextComponent>
          <div class="card-blue w-100 d-flex align-items-center mt-4">
            <img src="@/assets/images/corner-right-card-blue.png" class="corner-right" alt="" />
            <img src="@/assets/images/corner-left-card-blue.png" class="corner-left" alt="" />

            <div
              class="d-flex gap-3 align-items-center flex-wrap flex-sm-nowrap justify-content-center justify-content-md-start w-100"
            >
              <div class="w-auto">
                <img src="@/assets/images/robot-small.png" class="w-auto" alt="" />
              </div>

              <RichTextComponent
                v-if="dataSquidex?.section4[1]?.textContent"
                :text="dataSquidex?.section4[1]?.textContent"
              ></RichTextComponent>
              <LoaderTextLittleCardW100Component v-else></LoaderTextLittleCardW100Component>
            </div>
          </div>
        </div>
        <div
          class="col-lg-5 d-flex flex-column align-items-center justify-content-center mt-5 mt-lg-0"
          v-scroll-animate="'fade-up'"
        >
          <img src="@/assets/images/photo-building.png" class="w-100 px-5 px-md-0" alt="" />
        </div>
      </div>
      <div class="row justify-content-between mt-160-px" id="craObligation">
        <div class="timeline-node-html is-active m-auto mb-5 d-lg-none">2</div>
        <div class="col-12 col-lg-6" v-scroll-animate="'fade-up'">
          <div v-if="dataSquidex?.section5[0]?.textContent">
            <RichTextComponent :text="dataSquidex?.section5[0]?.textContent"></RichTextComponent>
            <!-- {{ dataSquidex?.section5[1]?.cols }} -->
            <div class="row" v-for="(item, index) in dataSquidex?.section5[1]?.cols">
              <div class="col-6 px-0">
                <RichTextComponent :text="item?.col1?.textContent"></RichTextComponent>
              </div>
              <div class="col-6">
                <RichTextComponent :text="item?.col2?.textContent"></RichTextComponent>
              </div>
            </div>
          </div>
          <LoaderTextComponent v-else></LoaderTextComponent>
        </div>
        <div
          class="col-lg-5 d-flex flex-column align-items-center justify-content-center mt-160-px mt-lg-0 pt-190-px"
          v-scroll-animate="'fade-up'"
        >
          <div class="position-relative w-100">
            <img class="robot-medium" src="@/assets/images/robot-medium.png" alt="" />

            <div class="card-blue w-100 d-flex align-items-center mt-4">
              <img src="@/assets/images/corner-right-card-blue.png" class="corner-right" alt="" />
              <img src="@/assets/images/corner-left-card-blue.png" class="corner-left" alt="" />

              <RichTextComponent
                v-if="dataSquidex?.section5[2]?.textContent"
                :text="dataSquidex?.section5[2]?.textContent"
              ></RichTextComponent>
              <LoaderTextLittleCardW100Component v-else></LoaderTextLittleCardW100Component>
            </div>
          </div>
        </div>
      </div>
      <div class="mt-160-px" id="whatYouHaveToDo">
        <div class="timeline-node-html is-active m-auto mb-5 d-lg-none">3</div>
        <RichTextComponent
          class="text-center px-60-px"
          v-if="dataSquidex?.section6?.[1]?.title?.textContent"
          :text="dataSquidex?.section6?.[1]?.title?.textContent"
        ></RichTextComponent>
        <LoaderTextComponent v-else></LoaderTextComponent>
        <div class="row mt-80-px gx-40-px" v-if="surveysWithFlip?.length > 0">
          <div
            class="col-12 col-lg-6 col-xxl-4 mb-4"
            v-for="(item, index) in surveysWithFlip"
            v-scroll-animate="'fade-up'"
          >
            <CardWithFlipComponent
              :item="item"
              :messages="dataSquidex?.section6?.[1]?.items"
              :surveyVersionId="surveyVersionId"
              class="mb-4"
            ></CardWithFlipComponent>
          </div>
        </div>
        <div v-else class="row mt-80-px gx-40-px">
          <LoaderCardSurveysComponent></LoaderCardSurveysComponent>
        </div>
        <div class="card-blue w-100 d-flex align-items-center mt-5">
          <img src="@/assets/images/corner-right-card-blue.png" class="corner-right" alt="" />
          <img src="@/assets/images/corner-left-card-blue.png" class="corner-left" alt="" />

          <div
            class="d-flex gap-3 align-items-center flex-wrap flex-sm-nowrap justify-content-center justify-content-md-start w-100"
          >
            <div class="w-auto">
              <img src="@/assets/images/robot-small.png" alt="" class="w-auto" />
            </div>

            <RichTextComponent
              v-if="dataSquidex?.section6?.[0]?.textContent"
              :text="dataSquidex?.section6?.[0]?.textContent"
            ></RichTextComponent>
            <LoaderTextLittleCardW100Component v-else></LoaderTextLittleCardW100Component>
          </div>
        </div>
      </div>
      <div class="row justify-content-between mt-160-px" id="useTools">
        <div class="col-12 col-lg-5" v-scroll-animate="'fade-up'">
          <div class="timeline-node-html is-active m-auto mb-5 d-lg-none">4</div>
          <RichTextComponent
            v-if="dataSquidex?.section7[0]?.textContent"
            :text="dataSquidex?.section7[0]?.textContent"
          ></RichTextComponent>
          <LoaderTextComponent v-else></LoaderTextComponent>
          <router-link
            type="button"
            class="btn btn-primary mt-5 btn-tools mx-auto m-xl-0"
            to="/tools"
          >
            {{ dataSquidex?.section7[1]?.plainText }}
          </router-link>
        </div>
        <div
          class="col-lg-6 d-flex flex-column align-items-center justify-content-center pt-170-px"
          v-scroll-animate="'fade-up'"
        >
          <div class="position-relative w-100">
            <img class="robot-medium" src="@/assets/images/robot-medium.png" alt="" />
            <div class="card-blue w-100 d-flex align-items-center mt-4 max-widtth-585-px">
              <img src="@/assets/images/corner-right-card-blue.png" class="corner-right" alt="" />
              <img src="@/assets/images/corner-left-card-blue.png" class="corner-left" alt="" />

              <RichTextComponent
                v-if="dataSquidex?.section7?.[2]?.textContent"
                :text="dataSquidex?.section7?.[2]?.textContent"
              ></RichTextComponent>
              <LoaderTextLittleCardW100Component v-else></LoaderTextLittleCardW100Component>
            </div>
          </div>
        </div>
      </div>
      <div class="row mt-160-px" id="whyMatter">
        <div
          class="col-12 col-lg-7 d-flex flex-column align-items-center align-items-lg-start justify-content-center mt-5 mt-md-0"
          v-scroll-animate="'fade-up'"
        >
          <div class="lottie-container" ref="lottieContainer" id="lottie-container"></div>
        </div>
        <div class="col-12 col-lg-5 order-first order-lg-last" v-scroll-animate="'fade-up'">
          <div class="timeline-node-html is-active m-auto mb-5 d-lg-none">5</div>
          <RichTextComponent
            v-if="dataSquidex?.section8[0]?.textContent"
            :text="dataSquidex?.section8[0]?.textContent"
          ></RichTextComponent>
          <LoaderTextComponent v-else></LoaderTextComponent>
        </div>
      </div>
      <div class="row justify-content-between mt-160-px" id="expectedOutput">
        <div class="col-12 col-lg-6" v-scroll-animate="'fade-up'">
          <div class="timeline-node-html is-active m-auto mb-5 d-lg-none">6</div>
          <RichTextComponent
            v-if="dataSquidex?.section9[0]?.textContent"
            :text="dataSquidex?.section9[0]?.textContent"
          ></RichTextComponent>
          <LoaderTextComponent v-else></LoaderTextComponent>
          <div class="card-blue w-100 d-flex align-items-center mt-4">
            <img src="@/assets/images/corner-right-card-blue.png" class="corner-right" alt="" />
            <img src="@/assets/images/corner-left-card-blue.png" class="corner-left" alt="" />

            <div
              class="d-flex gap-3 align-items-center flex-wrap flex-sm-nowrap justify-content-center justify-content-md-start w-100"
            >
              <div class="w-auto">
                <img src="@/assets/images/robot-small.png" class="w-auto" alt="" />
              </div>

              <RichTextComponent
                v-if="dataSquidex?.section9?.[1]?.textContent"
                :text="dataSquidex?.section9?.[1]?.textContent"
              ></RichTextComponent>
              <LoaderTextLittleCardW100Component v-else></LoaderTextLittleCardW100Component>
            </div>
          </div>
        </div>
        <div
          class="col-lg-5 d-flex flex-column align-items-center justify-content-center mt-5 mt-lg-0"
          v-scroll-animate="'fade-up'"
        >
          <img
            src="@/assets/images/photo-building-2.png"
            class="w-100 x-md-auto px-3 px-md-0"
            alt=""
          />
        </div>
      </div>
      <div class="mt-160-px pb-150-px" v-scroll-animate="'fade-up'">
        <RichTextComponent
          class="text-center mb-80-px"
          v-if="dataSquidex?.section10?.[0]?.textContent"
          :text="dataSquidex?.section10?.[0]?.textContent"
        ></RichTextComponent>
        <div class="carousel-card position-relative">
          <div class="row">
            <!-- bg-blue pe-0 -->
            <div class="col-12 col-lg bg-blue pe-0">
              <div
                class="lottie-container"
                ref="lottieContainerRobot"
                id="lottie-container-robot"
              ></div>
            </div>
            <div class="col-12 col-lg" style="min-width: 0; overflow: hidden">
              <div v-if="dataSquidex?.section10?.[1]?.items">
                <CarouselTextComponent
                  :dataSquidex="dataSquidex?.section10?.[1]?.items"
                ></CarouselTextComponent>
              </div>
              <LoaderTextComponent class="p-5" v-else></LoaderTextComponent>
            </div>
          </div>
        </div>
      </div>
      <!-- <div class="row justify-content-between mt-160-px align-items-center pb-5">
        <div class="col-12 col-lg-6" v-scroll-animate="'fade-up'">
          <RichTextComponent
            v-if="dataSquidex?.section11[0]?.textContent"
            :text="dataSquidex?.section11[0]?.textContent"
          ></RichTextComponent>
          <LoaderTextComponent v-else></LoaderTextComponent>
        </div>
        <div
          class="col-lg-5 d-flex flex-column align-items-center justify-content-center position-relative"
          v-scroll-animate="'fade-up'"
        >
          <img class="w-100" :src="dataSquidex?.section11[2]?.simpleImage" alt="" />
          <button type="button" class="btn btn-primary btn-section-11">
            {{ dataSquidex?.section11[1]?.plainText }}
          </button>
        </div>
      </div> -->
    </div>
  </div>
</template>
<script>
import lottie from 'lottie-web'
import SimpleHeroSectionComponent from '@/components/Others/GeneralComponents/SimpleHeroSectionComponent.vue'
import MenuComponent from '@/components/Others/MenuComponent.vue'
import RichTextComponent from '@/components/RichTextComponent.vue'
import CardWhiteSmallImgAndTitleComponent from '@/components/Others/GeneralComponents/CardWhiteSmallImgAndTitleComponent.vue'
import BlueDiagramComponent from '@/components/Others/GeneralComponents/BlueDiagramComponent.vue'
import LoaderTextComponent from '@/components/Loaders/LoaderTextComponent.vue'
import CardWithFlipComponent from '@/components/Others/GeneralComponents/CardWithFlipComponent.vue'
import LoaderTextLittleCardComponent from '@/components/Others/loaders/LoaderTextLittleCardComponent.vue'
import LoaderTextLittleCardW100Component from '@/components/Others/loaders/LoaderTextLittleCardW100Component.vue'
import LoaderTextCardSmallWhite from '@/components/Others/loaders/LoaderTextCardSmallWhite.vue'
import CarouselTextComponent from '@/components/Others/GeneralComponents/CarouselTextComponent.vue'
import { getCraRequirementsQuery } from '@/graphs/craRequirementsGraph'
import LoaderCardSurveysComponent from '@/components/Others/loaders/LoaderCardSurveysComponent.vue'
const animationPath = new URL('@/assets/images/cra-animation.json', import.meta.url).href
const animationRobot = new URL('@/assets/images/robot_hand_blink.json', import.meta.url).href
export default {
  name: '',
  components: {
    MenuComponent,
    SimpleHeroSectionComponent,
    RichTextComponent,
    CardWhiteSmallImgAndTitleComponent,
    BlueDiagramComponent,
    LoaderTextComponent,
    CardWithFlipComponent,
    CarouselTextComponent,
    LoaderTextLittleCardComponent,
    LoaderTextCardSmallWhite,
    LoaderTextLittleCardW100Component,
    LoaderCardSurveysComponent,
  },
  data() {
    return {
      maxProgress: 0,
      currentOffsetX: 100,
      currentOffsetY: 1300,
      currentDPath:
        'M756 125C625 152 464 172 533 258 548 277 760 380 810 422 920 514 861 559 803 610 528 866 239 696 182 685 93 649-12 739-15 837 7 1070 168 1134 230 1179 290 1220 373 1288 463 1323 544 1363 631 1428 646 1511 674 1622 261 1767 554 1969 685 2086 342 2138 380 2256S473 2445 502 2597',
      currentNodesConfig: [],
      pathLength: 0,
      svgConfigs: {
        xxl: {
          offsetX: 100,
          offsetY: 1300,
          d: 'M756 125C625 152 463 165 448 244 440 326 660 360 702 453 729 514 686 617 451 674 303 707 94 697 6 765-128 884 4 1062 25 1100 121 1228 103 1214 223 1321 288 1373 306 1390 339 1421 346 1428 530 1532 577 1622 624 1718 557 1879 497 1982 469 2032 374 2162 380 2256S463 2458 587 2515',
          nodes: [
            { percentage: 0, triggerIndex: 1 },
            { percentage: 0.15, triggerIndex: 2 },
            { percentage: 0.41, triggerIndex: 3 },
            { percentage: 0.73, triggerIndex: 4 },
            { percentage: 0.88, triggerIndex: 5 },
            { percentage: 1.0, triggerIndex: 6 },
          ],
        },
        xl: {
          offsetX: 100,
          offsetY: 1250,
          d: 'M625 209C497 245 441 307 491 370 553 474 571 485 603 522 631 543 733 832 480 841 383 844 40 777-8 875-65 979-15 1158-7 1230 16 1381 76 1423 169 1467 244 1503 292 1546 604 1609 675 1627 774 1765 742 1863 716 1954 499 2234 414 2372 321 2542 373 2955 396 3017S442 3129 515 3155',
          nodes: [
            { percentage: 0, triggerIndex: 1 },
            { percentage: 0.08, triggerIndex: 2 },
            { percentage: 0.32, triggerIndex: 3 },
            { percentage: 0.77, triggerIndex: 4 },
            { percentage: 0.9, triggerIndex: 5 },
            { percentage: 1, triggerIndex: 6 },
          ],
        },
        lg: {
          offsetX: 100,
          offsetY: 1600,
          d: 'M538 105C483 149 459 159 422 179 414 186 192 273 478 527 554 608 586 657 515 710 450 755 245 768 238 769 142 774 28 735-33 859-96 1018 66 1085 227 1126 349 1168 373 1288 463 1323 544 1363 631 1428 646 1511 674 1622 261 1767 554 1969 685 2086 254 2066 325 2199S497 2314 534 2485C545 2567 352 2558 325 2738Q299 2913 370 3087C390 3129 402 3152 474 3218',
          nodes: [
            { percentage: 0, triggerIndex: 1 },
            { percentage: 0.07, triggerIndex: 2 },
            { percentage: 0.28, triggerIndex: 3 },
            { percentage: 0.7, triggerIndex: 4 },
            { percentage: 0.88, triggerIndex: 5 },
            { percentage: 1.0, triggerIndex: 6 },
          ],
        },
      },

      timelineNodes: [],
      activeSectionIndex: 0,
      lang: 'en',
      codeOrganisation: null,
      organisationVat: null,
      emailRequest: null,
      dataSquidex: null,
      loaders: {},
      surveys: null,
      surveyVersionId: null,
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
      carouselItems: [1, 2, 3, 4, 5, 6, 7],
    }
  },
  methods: {
    GetSurveys() {
      this.loaders.areSurveysLoaded = false
      this.$axios
        .get(`/api/Survey/getPublicDetailsSurveys`)
        .then((response) => {
          this.surveys = response.data.filter((item) => item.ContentTag != 'collection')

          const item = this.surveys.find((item) => item?.ContentTag == 'awareness')
          if (item) {
            this.GetLastVersionId(item)
          }
          this.loaders.areSurveysLoaded = true
        })
        .catch((error) => {
          this.loaders.areSurveysLoaded = true
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    GetLastVersionId(item) {
      this.$axios
        .get(`/api/Survey/getLastVersionId?surveyId=${item.Id}`)
        .then((response) => {
          this.surveyVersionId = response.data
          const surveyData = {
            VersionId: this.surveyVersionId,
            SurveyName: item.Name,
          }
          // this.$emit('surveyVersionId', surveyData)
        })
        .catch(() => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    // SaveSurveyVersion(obj) {
    //   this.surveyVersionId = obj
    // },
    async GetHomeDataSquidex() {
      const lang = this.$utils.getCookie()

      const query = getCraRequirementsQuery(lang)
      this.loaders.isSquidexDataLoaded = false
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.findCraRequirementsSingleton?.data
          //remove language
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          //transform images
          cleanData = this.$utils.transformImageFields(cleanData)

          this.dataSquidex = cleanData
          this.loaders.isSquidexDataLoaded = true
        })
        .catch((error) => {
          this.loaders.isSquidexDataLoaded = true
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    ScrollToSection(id) {
      const element = document.getElementById(id)
      if (element) {
        const rect = element.getBoundingClientRect()
        const offset = rect.top + window.pageYOffset
        const centerY = offset - window.innerHeight / 2 + element.offsetHeight / 2
        window.scrollTo({
          top: centerY,
          behavior: 'smooth',
        })
      }
    },
    ScrollToSectionMobile(id) {
      const element = document.getElementById(id)
      if (element) {
        const rect = element.getBoundingClientRect()
        const offset = rect.top + window.pageYOffset - 120

        window.scrollTo({
          top: offset,
          behavior: 'smooth',
        })
      }
    },
  },
  computed: {
    surveysWithFlip() {
      const flips = this.dataSquidex?.section6?.[2]?.itemsFlip

      console.log(flips)
      const result = this.surveys?.map((survey) => {
        const flipItem = flips?.find((item) => item.contentTag === survey.ContentTag)
        return {
          ...survey,
          Flip: flipItem?.description ?? survey.Description,
          FlipTitle: flipItem?.title ?? survey.Name,
        }
      })
      return result
    },
  },
  async mounted() {
    const sections = [
      'beforeStart',
      'craObligation',
      'whatYouHaveToDo',
      'useTools',
      'whyMatter',
      'expectedOutput',
    ]
    const fadeHead = [2, 8, 3, 4, 4, 2, 5, 1, 1, 5, 2, 4, 4, 3, 8, 2]
    const offsetX = 100
    const offsetY = 1300

    const calculateMobilePositions = () => {
      this.mobileNodes = sections.map((id, index) => {
        const el = document.getElementById(id)
        return { topOffset: el ? el.offsetTop : 0, triggerIndex: index + 1 }
      })
    }

    // render progress of scroll line
    const updatePath = () => {
      if (window.innerWidth < 992) return
      const path = this.$refs.activePath
      const pathHead = this.$refs.pathHead
      if (!path || !pathHead || !this.pathLength) return

      const elements = sections.map((id) => document.getElementById(id)).filter((el) => el !== null)
      if (elements.length < 2) return

      const scrollPoint = window.scrollY + window.innerHeight / 2
      const firstTop = elements[0].offsetTop
      const lastTop = elements[elements.length - 1].offsetTop
      const totalScrollRange = lastTop - firstTop

      let currentProgress = 0
      if (scrollPoint <= firstTop) currentProgress = 0
      else if (scrollPoint >= lastTop) currentProgress = 1
      else currentProgress = (scrollPoint - firstTop) / totalScrollRange

      // 1. Păstrăm doar progresul maxim (linia nu mai dă înapoi)
      if (currentProgress > this.maxProgress) {
        this.maxProgress = currentProgress
      }

      // Folosim maxProgress pentru desenarea drumului albastru
      const currentDistance = this.maxProgress * this.pathLength

      path.style.strokeDashoffset = this.pathLength - currentDistance
      pathHead.style.strokeDasharray = `${currentDistance} ${fadeHead.join(' ')} ${this.pathLength}`

      // 2. Calculăm indexul secțiunii active pe baza progresului maxim atins
      let currentActiveIndex = 0
      this.currentNodesConfig.forEach((node) => {
        // Bulina devine activă doar dacă progresul maxim a trecut de ea
        if (this.maxProgress >= node.percentage) {
          currentActiveIndex = node.triggerIndex
        }
      })

      // Bulina albastră cu animație va fi DOAR ultima parcursă
      this.activeSectionIndex = currentActiveIndex
    }

    // calculate blue points positions (x,y) on the blue line
    const rebuildSVGGeometry = () => {
      if (window.innerWidth < 992) return
      const path = this.$refs.activePath
      const pathHead = this.$refs.pathHead
      if (!path || !pathHead) return

      // get length on blue road
      this.pathLength = path.getTotalLength()

      path.style.strokeDasharray = `${this.pathLength} ${this.pathLength}`
      path.style.strokeDashoffset = this.pathLength
      pathHead.style.strokeDasharray = `0 ${this.pathLength} ${fadeHead.join(' ')} ${this.pathLength}`

      // re-map the dots to the new percentages and coordinates of the new path
      this.timelineNodes = this.currentNodesConfig.map((config) => {
        const point = path.getPointAtLength(this.pathLength * config.percentage)
        return {
          x: point.x + this.currentOffsetX,
          y: point.y + this.currentOffsetY,
          triggerIndex: config.triggerIndex,
        }
      })
    }

    // recalculation on change breakpoints
    this.resizeHandler = () => {
      const width = window.innerWidth
      let targetConfig = this.svgConfigs.xxl

      if (width >= 1400) {
        targetConfig = this.svgConfigs.xxl
      } else if (width >= 1200 && width < 1400) {
        targetConfig = this.svgConfigs.xl
      } else if (width >= 992 && width < 1200) {
        targetConfig = this.svgConfigs.lg
      }

      // reactively update the component state
      this.currentDPath = targetConfig.d
      this.currentNodesConfig = targetConfig.nodes

      this.currentOffsetX = targetConfig.offsetX
      this.currentOffsetY = targetConfig.offsetY

      // wait for Vue to modify the "d" attributes of the paths in the DOM, then we read the new geometric lengths
      this.$nextTick(() => {
        rebuildSVGGeometry()
        calculateMobilePositions()
        updatePath()
      })
    }

    window.addEventListener('resize', this.resizeHandler)
    window.addEventListener('scroll', updatePath, { passive: true })

    // direct boot initialization
    this.resizeHandler()

    await this.GetHomeDataSquidex()

    setTimeout(() => {
      this.resizeHandler()
    }, 400)
    lottie.loadAnimation({
      container: this.$refs.lottieContainer,
      renderer: 'svg',
      loop: true,
      autoplay: true,
      path: animationPath,
    })
    lottie.loadAnimation({
      container: this.$refs.lottieContainerRobot,
      renderer: 'svg',
      loop: true,
      autoplay: true,
      path: animationRobot,
    })
  },
  created() {
    this.GetSurveys()
  },
}
</script>
<style scoped>
.bg-light-2 {
  background-image: url('@/assets/images/bg-light-2.png');
  background-size: cover;
  background-repeat: repeat;
  min-height: 1786px;
  overflow-x: hidden;
  overflow-y: hidden;
}
.bg-grey {
  background-color: #f6f7f9;
}

.card-blue {
  padding: 32px;
  background: linear-gradient(138.2deg, #1f82be 0%, #0a4a71 100%);
  box-shadow: 0px 5px 12px 1px #78787833;
  border-radius: 16px;
  color: #ffffff;
  font-size: 18px;
  position: relative;
  overflow: hidden;
}

.card-blue :deep(p:last-of-type) {
  margin-bottom: 0px;
}
.card-blue div:first-of-type {
  position: relative;
  z-index: 1;
}
.card-blue .corner-right {
  position: absolute;
  z-index: 0;
  top: 0px;
  right: 0px;
  height: 100%;
}
.card-blue .corner-left {
  position: absolute;
  z-index: 0;
  top: 0px;
  left: 0px;
}
.robot-medium {
  width: 220px;
  position: absolute;
  right: 0px;
  top: -100px;
  z-index: 3;
}
.carousel-card {
  background-color: #ffffff;
  border-radius: 24px;
  box-shadow: 0px 12px 64px 0px #64879e29;
  overflow: hidden;
}

.bg-blue {
  background-image: url('@/assets/images/bg-contact-responsive.webp');
  display: flex;
  align-items: center;
  justify-content: center;
  background-repeat: no-repeat;
  background-size: cover;
  background-position: right;
  min-height: 200px;
  padding: 24px;
}

.pt-190-px {
  padding-top: 50px;
}

@media (min-width: 992px) {
  .mt-160-px {
    margin-top: 160px;
  }
  .pt-190-px {
    padding-top: 190px;
  }
  .bg-blue {
    background-image: url('@/assets/images/bg-blue-cra-2.png');
    position: relative;
    display: flex;
    align-items: center;
    justify-content: start;
    background-repeat: no-repeat;
    background-size: cover;
    padding-left: 9%;
    min-height: 493px;
    max-width: 580px;
    width: 580px;
  }
  .figure-1 {
    display: block;
    position: absolute;
    top: 0px;
    right: 0px;
  }
}

:deep(.richtext) ul li {
  margin-bottom: 12px;
}

.btn-section-11 {
  position: absolute;
  bottom: 10px;
}

.timeline-wrapper {
  position: absolute;
  inset: 0;
  pointer-events: none;
}

.timeline-svg {
  height: 2500px;
  overflow: visible;
}

.timeline-path-bg {
  fill: none;
  stroke: #9ec9e7;
  stroke-width: 2;

  stroke-dasharray: 8 10;
}

.timeline-path-active {
  fill: none;
  stroke: #2898d9;
  stroke-width: 2;
  stroke-linecap: round;
  stroke-linejoin: round;
  transition: stroke-dashoffset 0.15s linear;
}

.timeline-node-html {
  width: 60px;
  height: 60px;
  border: 2px solid #ffffff;
  background: linear-gradient(138.2deg, #1f82be 0%, #0a4a71 100%);
  color: #ffffff;
  border-radius: 50%;
  font-size: 36px;
  font-weight: 600;
  display: flex;
  align-items: center;
  justify-content: center;
  box-shadow: 1px 1px 7.5px 0px #0c3c5a4d;
  transition: all 5s ease;
  border-color: #ffffff;
  position: relative;
}

.timeline-node-html.is-active {
  background: linear-gradient(138.2deg, #1f82be 0%, #0a4a71 100%);
  box-shadow: 1px 4px 12px 0px #0a4a7180;
}
.timeline-node-html.is-active::before {
  position: absolute;
  content: '';
  background-image: url('@/assets/images/active-blue-point.png');
  background-size: 95px 95px;
  background-repeat: no-repeat;
  width: 106px;
  height: 106px;
  transition: all 5s ease;
  top: -19px;
  left: -19px;
  transition: all 0.3s;
}
.timeline-path-bg {
  fill: none;
  stroke: #9ec9e7;
  stroke-width: 2;
  stroke-dasharray: 8 10;
}
.timeline-path-active {
  fill: none;
  stroke: #1f82be;
  stroke-width: 2;
  transition: stroke-dashoffset 0.1s ease-out;
}
.timeline-path-head {
  fill: none;
  stroke: #1f82be;
  stroke-width: 2;
  stroke-linecap: round;
  stroke-linejoin: round;
  transition: stroke-dasharray 0.1s ease-out;
}

.mt-80-px {
  margin-top: 30px;
}
.mt-60-px {
  margin-top: 30px;
}

.mt-140-px {
  margin-top: 70px;
}

.mt-160-px {
  margin-top: 80px;
}

.robot-img {
  width: 90px;
  min-width: 90px;
  height: auto;
  flex-shrink: 0;
}

.lottie-container {
  width: 150px;
}

@media (min-width: 768px) {
  .lottie-container {
    width: auto;
  }
  .mt-80-px {
    margin-top: 80px;
  }
  .mt-60-px {
    margin-top: 60px;
  }
  .mt-140-px {
    margin-top: 140px;
  }
  .mt-160-px {
    margin-top: 160px;
  }

  .robot-medium {
    width: auto;
    position: absolute;
    right: 0px;
    top: -180px;
    z-index: 3;
  }
  .px-60-px {
    padding: 0px 100px;
  }
}

.gx-40-px {
  --bs-gutter-x: 40px;
}

.btn-tools {
  width: fit-content;
}
.max-widtth-585-px {
  max-width: 585px;
}

.pt-170-px {
  padding-top: 170px;
}
</style>
