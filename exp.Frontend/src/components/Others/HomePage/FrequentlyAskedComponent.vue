<template>
  <div class="container-lg p-se-20-px frequently-asked-section">
    <CollapseComponent v-if="dataSquidex?.items" :dataSquidex="dataSquidex"></CollapseComponent>
    <LoaderTextComponent v-else></LoaderTextComponent>
  </div>
</template>
<script>
import CollapseComponent from '../CollapseComponent.vue'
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
    CollapseComponent,
    LoaderTextComponent,
  },
  data() {
    return {}
  },
}
</script>
<style scoped>



</style>
