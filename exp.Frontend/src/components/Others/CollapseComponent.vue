<template>
  <div class="container-lg p-se-20-px collapse-component">
    <RichTextComponent class="text-center" :text="dataSquidex?.text?.textContent"></RichTextComponent>

    <div class="accordion accordion-flush" :id="`${dataSquidex?.id}`">
      <div class="accordion-item" v-for="(item, index) in dataSquidex?.items" :key="item.id">
        <h2 class="accordion-header" :id="`heading-${dataSquidex?.id}-${item.id}`">
          <button
            class="accordion-button collapsed"
            type="button"
            data-bs-toggle="collapse"
            :data-bs-target="`#collapse-faq-${item.id}`"
            aria-expanded="false"
            :aria-controls="`collapse-faq-${item.id}`"
          >
            {{ item.title }}
          </button>
        </h2>
        <div
          :id="`collapse-faq-${item.id}`"
          class="accordion-collapse collapse"
          :aria-labelledby="`heading-${dataSquidex?.id}-${item.id}`"
          :data-bs-parent="`#${dataSquidex?.id}`"
        >
          <div class="accordion-body"><div v-html="item?.content?.textContent"></div></div>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import RichTextComponent from '../RichTextComponent.vue'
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
  },
  data() {
    return {}
  },
}
</script>
<style scoped>
.collapse-component {
  padding-top: 95px;
}
.title {
  color: var(--neutral-900);
  font-size: 36px;
  margin-bottom: 40px;
  font-weight: 600 !important;
  font-family: 'Roboto Condensed';
  text-align: center;
  margin-bottom: 24px;
}

.accordion-item {
  background-color: transparent;
}

.accordion-body {
  padding: 0px 24px 24px 24px;
  color: #525e6f;
  font-size: 15px;
}

.accordion-button {
  min-height: 60px;
  background-color: transparent;
  color: var(--neutral-900);
  font-weight: 600;
  font-size: 18px;
  padding: 4px 0px;
  overflow-wrap: anywhere;
}
.accordion-button:not(.collapsed) {
  color: var(--neutral-900);
  background-color: transparent;
  box-shadow: none;
}
.accordion-button:focus {
  z-index: 3;
  outline: 0;
  box-shadow: none;
}

.accordion-button::after {
  flex-shrink: 0;
  width: 26px;
  height: 26px;
  margin-left: auto;
  content: '';
  background-image: url('@/assets/images/icon-plus.svg');
  background-repeat: no-repeat;
  background-size: 100%;
  transition: var(--bs-accordion-btn-icon-transition);
}

.accordion-button:not(.collapsed)::after {
  background-image: url('@/assets/images/icon-minus.svg');
  transform: var(--bs-accordion-btn-icon-transform);
}

@media (min-width: 768px) {
  .collapse-component {
    padding-top: 120px;
  }
  .accordion-button {
    min-height: 60px;
    font-size: 20px;
    padding: 20px 24px;
  }
  .accordion-button::after {
    width: 32px;
  }
}
@media (min-width: 1200px) {
  .title {
    font-size: 48px;
    margin-bottom: 68px;
  }
}
</style>
