<template>
  <div class="inner-box mb-3">
    <div class="flex-between-center">
      <h4 class="color-N-900 fw-600 mb-3 me-4">
        <span v-if="index != ''">{{ index }}. </span> {{ modelValue.Title }}
      </h4>
      <div
        v-if="!this.organisationSurveyIdProp && !itsFirstSurvey"
        @click="$emit('AIgenerate')"
        class="ai-icon"
      ></div>
    </div>

    <div class="d-flex gap-3 mb-4 wrap" v-if="modelValue.Attachments.length > 0">
      <button
        type="button"
        v-for="(atch, index) in modelValue.Attachments"
        @click="$emit('openAnnex', atch.Name, index)"
        class="btn btn-annex"
      >
        {{ atch.Name }}
      </button>
    </div>
    <h6 v-if="modelValue.Description != ''" class="color-grey fs-12px">
      <i>{{ modelValue.Description }}</i>
    </h6>
    <div class="row" v-if="disabledField">
      <div
        class="col-12"
        :class="{ 'col-lg-6 col-xxl': !LongQuestion(modelValue.Answers) }"
        v-for="(item, indexAns) in modelValue.Answers"
      >
        <div
          v-if="item.Answer != 'Other'"
          class="inactive-control d-flex gap-3 align-items-start mt-2"
        >
          <img v-if="!item.Check" src="@/assets/images/icon-check.svg" alt="" /><img
            v-else
            src="@/assets/images/check-blue.svg"
            alt=""
          />
          {{ item.Answer }} {{ item.Comment ? ` - ${item.Comment}` : '' }}
        </div>

        <div v-else class="inactive-control gap-3 mt-2">
          <img v-if="!item.Check" src="@/assets/images/icon-check.svg" alt="" /><img
            v-else
            src="@/assets/images/check-blue.svg"
            alt=""
          />{{ item.Check == true ? item.Mentions : item.Answer }}
        </div>
      </div>
    </div>
    <div class="row" v-else>
      <div
        class="col-12"
        :class="{ 'col-lg-6 col-xxl': !LongQuestion(modelValue.Answers) }"
        v-for="(item, indexAns) in modelValue.Answers"
      >
        <label
          class="form-check w-100 mt-2"
          :class="{ 'blue-bg': item.Check }"
          v-if="item.Answer != 'Other'"
          :for="`${modelValue.Id}${indexAns}`"
        >
          <input
            class="form-check-input"
            type="checkbox"
            :checked="item.Check"
            @click="SendAnswer(item)"
            :id="`${modelValue.Id}${indexAns}`"
          />

          <span class="form-check-label ps-2">
            {{ item.Answer }} {{ item.Comment ? ` - ${item.Comment}` : '' }}
          </span>
        </label>

        <label class="form-check w-100 mt-2" :class="{ 'blue-bg': item.Check }" v-else>
          <input
            class="form-check-input"
            type="checkbox"
            :checked="item.Check"
            @click="SendAnswer(item)"
            :id="`${modelValue.Id}${indexAns}`"
          />
          <span class="form-check-label w-100 ps-2 d-flex flex-column gap-2">
            <input
              :class="{ 'blue-bg': item.Check }"
              v-model.lazy="item.Mentions"
              @focus="SelectValueOnFocus(item)"
              @change="SendAnswer(item)"
              type="text"
              class="complete-others"
              :placeholder="other?.otherPlaceholder"
              @click.stop="SendAnswer(item)"
              @input="UpdateAnswerWhenMention()"
              :id="`${modelValue.Id}${indexAns}-mention`"
              autocomplete="off"
            />
          </span>
        </label>
      </div>
    </div>
  </div>

  <div v-for="(answer, index) in modelValue.Answers">
    <YellowMessageComponent
      v-if="answer.Prompt"
      :promptText="answer.Prompt"
    ></YellowMessageComponent>
  </div>
</template>
<script>
import YellowMessageComponent from './YellowMessageComponent.vue'
export default {
  inheritAttrs: false,
  name: 'CheckComponent',
  components: {
    YellowMessageComponent,
  },
  emits: ['updateSurvey', 'getProgress', 'update:modelValue', 'openAnnex', 'AIgenerate'],
  props: {
    organisationSurveyIdProp: null,
    disabledField: {
      type: Boolean,
      default() {
        false
      },
    },
    name: {
      type: String,
      default: '',
    },
    index: {
      type: Number,
      default: 0,
    },
    other: Object,
    modelValue: {
      type: Object,
      default: {
        Id: null,
        Title: '',
        Description: null,
        Answers: [],
        Answer: '',
        Type: '',
        ParentId: null,
      },
    },
  },
  data() {
    return {
      copyAnswer: null,
    }
  },
  computed: {
    itsFirstSurvey() {
      const name = this.$route.name
      return name === 'first-survey' ? true : false
    },
  },
  methods: {
    SelectValueOnFocus(value) {},
    LongQuestion(answers) {
      if (answers) {
        const hasLongAnswer = answers.some(
          (a) => a.Answer.length > 30 || (a.Comment !== null && a.Comment.length > 30),
        )
        return hasLongAnswer
      }
    },
    UpdateAnswerWhenMention() {
      this.$emit('update:modelValue', this.modelValue)
    },
    SendAnswer(selectedItem) {
      const previousAnswers = this.modelValue.Answers.map((a) => ({ ...a }))

      const url =
        this.$route.name == 'first-survey'
          ? `/api/Survey/addPublicAnswersQuestion`
          : `/api/Survey/addAnswersQuestion`

      const obj = {
        QuestionId: this.modelValue.Id,
        OrganizationSurveyId: this.organisationSurveyIdProp
          ? this.organisationSurveyIdProp
          : this.$route.params.surveyId,
        Answer: selectedItem.Id.toString(),
        Mentions: selectedItem.Answer === 'Other' ? selectedItem.Mentions : null,
      }

      this.$axios
        .post(url, obj)
        .then(() => {
          selectedItem.Check = !selectedItem.Check

          if (!selectedItem.Check && selectedItem.Answer === 'Other') {
            selectedItem.Mentions = null
          }

          this.modelValue.Answers.forEach((item) => {
            if (item.Check) {
              this.$emit('update:modelValue', { ...this.modelValue })
            }
          })

          this.$emit('update:modelValue', { ...this.modelValue })
          this.$emit('updateSurvey')
          this.$emit('getProgress')
        })
        .catch(() => {
          // rollback la starea anterioară
          this.modelValue.Answers.forEach((item, i) => {
            item.Check = previousAnswers[i].Check
            item.Mentions = previousAnswers[i].Mentions
          })
        })
    },
  },
  watch: {
    modelValue: {
      handler(val) {
        if (this.copyAnswer == null) {
          this.copyAnswer = JSON.parse(JSON.stringify(val.Answer))
        }
      },
      immediate: true,
      deep: true,
    },
  },
}
</script>
<style scoped>
.form-check {
  min-height: 40px;
  border: 1px solid var(--neutral-200);
  padding: 6px;
  padding-left: 35px;
  border-radius: 8px;
  width: 100%;
  cursor: pointer;
  display: flex;
  align-items: center;
}

.form-check-input {
  background-image: url('@/assets/images/checkbox-empty.svg');
  width: 20px;
  height: 20px;
  margin-top: -1px;
  border: none;
  cursor: pointer;
}

.form-check-input:checked[type='checkbox'] {
  --bs-form-check-bg-image: none;
  background-image: url('@/assets/images/checkbox-checked.svg');
}

.form-check-input:checked {
  background-color: transparent;
  border-color: transparent;
}

.form-check-input:focus {
  outline: 0;
  box-shadow: none;
}
.form-check-label {
  margin-left: 10px;
  cursor: pointer;
}

.inner-box {
  padding: 16px;
  border: 1px solid var(--neutral-100);
  border-radius: 16px;
  background-color: #ffffff;
  box-shadow: 0px 12px 64px 0px #64879e29;
}
.row {
  --bs-gutter-x: 12px;
}
.complete-others {
  border: none;
  font-size: 15px;
  width: 100%;
  color: var(--neutral-700);
}
.complete-others:focus-visible {
  outline: none;
}
.complete-others::placeholder {
  font-style: italic;
}

.blue-bg {
  background-color: #f0f8ff;
}

@media (min-width: 992px) {
  .form-check {
    min-height: 48px;
    padding: 12px;
    padding-left: 35px;
  }

  .inner-box {
    padding: 24px;
  }
}
</style>
