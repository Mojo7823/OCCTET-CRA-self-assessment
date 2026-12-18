import { createStore } from 'vuex'

const oxiStore = createStore({
  state: {
    prepareOxi: {
      IntroductionText: null,
      Title: null,
      Description: null,
      Prompt: null,
      Date: new Date(),
    },
  },
  getters: {
    getPreparedOxi: (state) => state.prepareOxi,
  },
  actions: {},
  mutations: {
    PREPARE_OXI(state, { introductionText, title, description, prompt }) {
      state.prepareOxi.IntroductionText = introductionText || null
      state.prepareOxi.Title = title
      state.prepareOxi.Description = description
      state.prepareOxi.Prompt = prompt
      state.prepareOxi.Date = new Date()
    },
  },
})

export default oxiStore
