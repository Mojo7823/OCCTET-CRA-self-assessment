<template>
  <h6 v-if="!answer && submitted" class="error-message mb-3">{{ text?.fieldRequired }}</h6>
  <h6 v-if="answer?.Answer == 'Other' && !answer.Mentions && submitted" class="error-message mb-3">
    {{ text?.other }}
  </h6>
</template>
<script>
export default {
  name: 'ValidationComponent',
  props: {
    answer: {
      default() {
        return null
      },
    },
    submitted: {
      default() {
        return null
      },
    },
    text: Object,
  },
  data() {
    return {}
  },
}
</script>
<style scoped></style>
