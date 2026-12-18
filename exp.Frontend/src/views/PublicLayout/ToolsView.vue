<template>
  <MenuComponent></MenuComponent>
  <HeroSectionWithLights :dataSquidex="dataSquidex?.section1" id="home"></HeroSectionWithLights>

  <div class="bg-light-2">
    <div class="container-lg mt-80-px position-relative p-se-20-px pb-130-px">
      <div class="white-box mb-4">
        <div class="row gutter-12-px">
          <div class="col-12 col-sm-6 col-lg">
            <label for="search-text-requests" class="form-label">{{
              dataSquidex?.filters?.[0]?.label
            }}</label>
            <div class="input-group flex-nowrap">
              <span class="input-group-text"
                ><img src="@/assets/images/search.svg" alt="search"
              /></span>
              <input
                v-model="filter.SearchText"
                class="form-control"
                type="text"
                id="search-text-requests"
                :placeholder="dataSquidex?.filters?.[0]?.placeholder || 'Search'"
                autocomplete="off"
              />
            </div>
          </div>
          <div class="col-12 col-sm-6 col-lg mt-3 mt-sm-0">
            <div class="position-relative">
              <label class="form-label">{{ dataSquidex?.filters?.[1]?.label }}</label>
              <multiselect
                class="custom-multiselect"
                v-model="filter.ProductType"
                :options="toolsCategories"
                :placeholder="dataSquidex?.filters?.[1]?.placeholder"
                selected-label=""
                deselect-label=""
                select-label=""
                label="name"
              ></multiselect>
              <img
                v-if="filter.ProductType != null"
                src="/src/assets/images/x-reset.svg"
                alt=""
                class="button-reset-multiselect"
                @click="filter.ProductType = null"
              />
            </div>
          </div>
          <!-- {{ toolsFunctionalities }}
          {{ toolsTags }} -->
          <div class="col-12 col-sm-6 col-lg mt-3 mt-lg-0">
            <div class="position-relative">
              <label class="form-label">{{ dataSquidex?.filters?.[2]?.label }}</label>
              <multiselect
                class="custom-multiselect"
                v-model="filter.Functionality"
                :options="toolsFunctionalities"
                :placeholder="dataSquidex?.filters?.[2]?.placeholder"
                selected-label=""
                deselect-label=""
                select-label=""
                label="tag"
                track-by="tag"
                :multiple="true"
              ></multiselect>
              <!-- <img
                v-if="filter.Functionality != null"
                src="/src/assets/images/x-reset.svg"
                alt=""
                class="button-reset-multiselect"
                @click="filter.Functionality = null"
              /> -->
            </div>
          </div>
          <div class="col-12 col-sm-6 col-lg mt-3 mt-lg-0">
            <div class="position-relative">
              <label class="form-label">{{ dataSquidex?.filters?.[3]?.label }}</label>
              <multiselect
                class="custom-multiselect"
                v-model="filter.Tag"
                :options="toolsTags"
                :placeholder="dataSquidex?.filters?.[3]?.placeholder"
                selected-label=""
                deselect-label=""
                select-label=""
                label="tag"
                track-by="tag"
                :multiple="true"
              ></multiselect>
              <!-- <img
                v-if="filter.Tag != null"
                src="/src/assets/images/x-reset.svg"
                alt=""
                class="button-reset-multiselect"
                @click="filter.Tag = null"
              /> -->
            </div>
          </div>
          <div class="col-12 col-lg-auto mt-3 mt-lg-0">
            <div class="h-100 d-flex justify-content-end align-items-end gap-2">
              <button type="button" @click="GetRequests()" class="btn action">
                <img src="@/assets/images/filter.svg" alt="" />
              </button>
              <button type="button" @click="ResetFilters()" class="btn action">
                <img src="@/assets/images/delete.svg" alt="" />
              </button>
            </div>
          </div>
        </div>
      </div>
      <OxyQuestionCard
        @filter-tools="FilterByOxy"
        @tools-loading="
          ($event) => {
            toolsLoading = $event
          }
        "
      />
      <LoaderTableComponent class="mt-5" v-if="toolsLoading" />
      <template v-else>
        <div v-for="(category, index) in toolsByCategory">
          <h2 class="fs-24-px fw-600 color-N-900 mb-4 mt-5">
            {{ category?.name }}
          </h2>
          <div class="row g-4">
            <div
              class="col-12 col-md-6 col-lg-4"
              v-for="(item, index) in category?.items"
              :key="index"
            >
              <ToolCardComponent
                @seeTool="SeeTool(item)"
                :cardInfo="item"
                :cardBtn="dataSquidex?.section2?.cardsBtnText"
                :cardCategory1text="dataSquidex?.section2?.cardCategory1text"
              />
            </div>
          </div>
          <div v-if="category.allFilteredItems.length > 3" class="text-center mt-4">
            <button type="button" class="btn btn-expand" @click="ToggleCategory(category.key)">
              <img
                src="@/assets/images/arrow-expand.svg"
                alt="Toggle category"
                class="arrow-icon"
                :class="{ 'is-expanded': category.isExpanded }"
              />
            </button>
          </div>
        </div>
      </template>
      <NotFoundComponent
        class="mt-5"
        v-if="!toolsByCategory?.length > 0"
        :text="dataSquidex?.msgNotFound ? dataSquidex?.msgNotFound : 'No tool found'"
      ></NotFoundComponent>
    </div>
  </div>
  <SeeToolComponent
    :cardInfo="selectedTool"
    :cardBtn="dataSquidex?.section2?.cardsBtn"
    :cardCategory1text="dataSquidex?.section2?.cardCategory1text"
    :useCasesText="dataSquidex?.section2?.useCasesText"
  ></SeeToolComponent>
</template>

<script>
import MenuComponent from '@/components/Others/MenuComponent.vue'
import HeroSectionWithLights from '@/components/Others/GeneralComponents/HeroSectionWithLights.vue'
import ToolCardComponent from '@/components/Others/GeneralComponents/ToolCardComponent.vue'
import SeeToolComponent from '@/components/Modals/SeeToolComponent.vue'
import { getToolsQuery } from '@/graphs/toolsGraph'
import { getToolsFunctionalitiesQuery } from '@/graphs/toolsFunctionalitiesGraph'
import { getToolsTagsQuery } from '@/graphs/toolsTagsGraph'
import { getToolCategoriesQuery } from '@/graphs/toolCategoriesGraph'
import OxyQuestionCard from '@/components/Others/GeneralComponents/OxyQuestionCard.vue'
import NotFoundComponent from '@/components/Others/NotFoundComponent.vue'
import LoaderTableComponent from '@/components/Others/loaders/LoaderTableComponent.vue'
export default {
  name: 'HomePage',
  components: {
    MenuComponent,
    HeroSectionWithLights,
    ToolCardComponent,
    SeeToolComponent,
    OxyQuestionCard,
    NotFoundComponent,
    LoaderTableComponent,
  },
  data() {
    return {
      lang: 'en',
      dataSquidex: null,
      loaders: {},
      filter: {
        PageSize: 6,
        PageNumber: 1,
        OrderBy: 'RegistrationDate_desc',
        SearchText: '',
        ProductType: null,
        Functionality: null,
        Tag: null,
      },

      selectedTool: null,
      productTypes: [],
      organizationalNeeds: [],
      tools: [],
      services: [],
      otherTools: [],
      toolsTags: [],
      toolsFunctionalities: [],
      toolsCategories: [],
      expandedCategories: {},
      toolsLoading: false,
      //
      oxySuggestedToolsById: [],
      oxyHasSuggested: false,
    }
  },
  computed: {
    toolsByCategory() {
      if (!this.toolsCategories || this.toolsCategories.length === 0) return []
      const allTools =
        this.dataSquidex?.cards?.map((item) => ({ id: item.id, ...item?.data })) || []

      const items = this.toolsCategories
        .map((category) => {
          const toolsInSubcategory = allTools.filter((item) => {
            return item.category?.some((cat) => cat.data?.key === category.key)
          })

          let filteredItems = this.filterItems(toolsInSubcategory)
          if (this.oxyHasSuggested)
            filteredItems = filteredItems.filter((item) =>
              this.oxySuggestedToolsById.includes(item.id),
            )

          const isExpanded = !!this.expandedCategories[category.key]
          return {
            ...category,
            allFilteredItems: filteredItems,
            items: isExpanded ? filteredItems : filteredItems.slice(0, 3),
            isExpanded: isExpanded,
          }
        })
        .filter((category) => category.allFilteredItems.length > 0)
      return items
    },
  },
  methods: {
    FilterByOxy(params) {
      console.log(params)
      this.oxyHasSuggested = params.oxyHasSuggested
      this.oxySuggestedToolsById = params.toolsId
    },
    ToggleCategory(categoryKey) {
      this.expandedCategories[categoryKey] = !this.expandedCategories[categoryKey]
    },
    ResetFilters() {
      this.filter.ProductType = null
      this.filter.Functionality = null
    },
    SeeTool(cardInfo) {
      this.selectedTool = cardInfo
      $('#seeToolModal').modal('show')
    },
    async GetToolsTags() {
      const lang = this.$utils.getCookie()
      const query = getToolsTagsQuery(lang)
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.queryToolsTagsContents
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          cleanData = this.$utils.transformImageFields(cleanData)
          this.toolsTags = cleanData.map((item) => item.data)
        })
        .catch((error) => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },

    async GetToolsFunctionalitiesQuery() {
      const lang = this.$utils.getCookie()
      const query = getToolsFunctionalitiesQuery(lang)
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.queryToolsFunctionalitiesContents
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          cleanData = this.$utils.transformImageFields(cleanData)
          this.toolsFunctionalities = cleanData.map((item) => item.data)
        })
        .catch((error) => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    async GetToolsCategories() {
      const lang = this.$utils.getCookie()
      const query = getToolCategoriesQuery(lang)
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.queryToolCategoriesContents
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          cleanData = this.$utils.transformImageFields(cleanData)
          this.toolsCategories = cleanData.map((item) => item?.data)
        })
        .catch((error) => {
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    async GetHomeDataSquidex() {
      const lang = this.$utils.getCookie()
      const query = getToolsQuery(lang)
      this.loaders.isSquidexDataLoaded = false
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          const raw = response.data?.data?.findToolsSingleton?.data
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          cleanData = this.$utils.transformImageFields(cleanData)
          this.dataSquidex = cleanData
          this.loaders.isSquidexDataLoaded = true
        })
        .catch((error) => {
          this.loaders.isSquidexDataLoaded = true
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },

    filterItems(items) {
      if (!items || items.length === 0) return []

      const search = this.filter.SearchText.toLowerCase().trim()
      const productType = this.filter.ProductType?.item || this.filter.ProductType
      const fnct = this.filter.Functionality
      const tag = this.filter.Tag

      return items.filter((item) => {
        const matchSearch =
          !search ||
          item.title?.toLowerCase().includes(search) ||
          item.description?.toLowerCase().includes(search)

        let matchFunctionality = true
        if (fnct && fnct.length > 0) {
          const selectedTags = fnct.map((f) => f.tag).filter(Boolean)
          const itemTags = item.functionalities
            ? item.functionalities.map((on) => on.data?.tag).filter(Boolean)
            : []
          matchFunctionality = selectedTags.every((tag) => itemTags.includes(tag))
        }
        let matchTag = true
        if (tag && tag.length > 0) {
          const selectedTags = tag.map((f) => f.tag || f.tag).filter(Boolean)
          const itemTags = item.tags ? item.tags.map((on) => on.data?.tag).filter(Boolean) : []
          matchTag = selectedTags.every((tag) => itemTags.includes(tag))
        }
        let matchProductType = true
        if (this.filter.ProductType) {
          const selectedKey = this.filter.ProductType.key
          matchProductType =
            item.category &&
            item.category.some((cat) => {
              return cat.data?.key === selectedKey
            })
        }

        return matchSearch && matchFunctionality && matchTag && matchProductType
      })
    },
  },
  async mounted() {
    await this.GetToolsCategories()
    await this.GetHomeDataSquidex()
    this.GetToolsTags()
    this.GetToolsFunctionalitiesQuery()
  },
}
</script>

<style scoped>
.bg-light-2 {
  background-image: url('@/assets/images/bg-light-2-tools.png');
  background-size: cover;
  background-repeat: repeat;
  min-height: 1786px;
}
.bg-grey {
  background-color: #f6f7f9;
}

.btn.action {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 48px;
  height: 48px;
  border: 1px solid var(--neutral-200);
}

:deep(.custom-multiselect) .multiselect__select::before {
  top: 13px;
}

.btn-expand {
  background: transparent;
  border: none;
  padding: 8px;
  cursor: pointer;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  transition: opacity 0.2s ease transform 0.3s;
}

.btn-expand:hover {
  opacity: 0.8;
  transform: scale(1.1);
}
.arrow-icon {
  width: 28px;
  height: 28px;
  transition: transform 0.3s ease-in-out;
}

.arrow-icon.is-expanded {
  transform: rotate(180deg);
}
</style>
