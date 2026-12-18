<template>
  <div class="position-relative bg-form d-none d-xl-block">
    <div class="centered-text interior-padding">
      <RichTextComponent
        v-if="dataSquidex?.[0]?.textContent"
        :text="dataSquidex?.[0]?.textContent"
      ></RichTextComponent>
      <LoaderTextLittleCardComponent v-else></LoaderTextLittleCardComponent>
    </div>

    <div class="row h-100">
      <div class="col-6 d-flex flex-column align-items-end justify-content-between">
        <div
          class="d-flex me-145-px align-items-center gap-3 reveal delay-1"
          @click="$emit('scroll', 'beforeStart')"
        >
          <div class="card-transparent text-start" v-if="dataSquidex?.[1]?.items?.[0]?.text1">
            <h5 class="card-title mb-3">{{ dataSquidex?.[1]?.items?.[0]?.text1 }}</h5>
            <h4>{{ dataSquidex?.[1]?.items?.[0]?.text2 }}</h4>
          </div>
          <LoaderTextLittleCardComponent v-else></LoaderTextLittleCardComponent>
          <div class="blue-circle">1</div>
        </div>
        <div
          class="d-flex me-290-px align-items-center gap-3 reveal delay-6"
          @click="$emit('scroll', 'expectedOutput')"
        >
          <div class="card-transparent text-start" v-if="dataSquidex?.[1]?.items?.[5]?.text1">
            <h5 class="card-title mb-3">{{ dataSquidex?.[1]?.items?.[5]?.text1 }}</h5>
            <h4>{{ dataSquidex?.[1]?.items?.[5]?.text2 }}</h4>
          </div>
          <LoaderTextLittleCardComponent v-else></LoaderTextLittleCardComponent>
          <div class="blue-circle">6</div>
        </div>
        <div
          class="d-flex me-145-px align-items-center gap-3 reveal delay-5"
          @click="$emit('scroll', 'whyMatter')"
        >
          <div class="card-transparent text-start" v-if="dataSquidex?.[1]?.items?.[4]?.text1">
            <h5 class="card-title mb-3">{{ dataSquidex?.[1]?.items?.[4]?.text1 }}</h5>
            <h4>{{ dataSquidex?.[1]?.items?.[4]?.text2 }}</h4>
          </div>
          <LoaderTextLittleCardComponent v-else></LoaderTextLittleCardComponent>
          <div class="blue-circle">5</div>
        </div>
      </div>
      <div class="col-6 d-flex flex-column align-items-start justify-content-between">
        <div
          class="d-flex ms-145-px align-items-center gap-3 reveal delay-2"
          @click="$emit('scroll', 'craObligation')"
        >
          <div class="blue-circle">2</div>
          <div class="card-transparent text-start" v-if="dataSquidex?.[1]?.items?.[1]?.text1">
            <h5 class="card-title mb-3">{{ dataSquidex?.[1]?.items?.[1]?.text1 }}</h5>
            <h4>{{ dataSquidex?.[1]?.items?.[1]?.text2 }}</h4>
          </div>
          <LoaderTextLittleCardComponent v-else></LoaderTextLittleCardComponent>
        </div>
        <div
          class="d-flex ms-290-px align-items-center gap-3 reveal delay-3"
          @click="$emit('scroll', 'whatYouHaveToDo')"
        >
          <div class="blue-circle">3</div>
          <div class="card-transparent text-start" v-if="dataSquidex?.[1]?.items?.[2]?.text1">
            <h5 class="card-title mb-3">{{ dataSquidex?.[1]?.items?.[2]?.text1 }}</h5>
            <h4>{{ dataSquidex?.[1]?.items?.[2]?.text2 }}</h4>
          </div>
          <LoaderTextLittleCardComponent v-else></LoaderTextLittleCardComponent>
        </div>
        <div
          class="d-flex ms-145-px align-items-center gap-3 reveal delay-4"
          @click="$emit('scroll', 'useTools')"
        >
          <div class="blue-circle">4</div>
          <div class="card-transparent text-start" v-if="dataSquidex?.[1]?.items?.[3]?.text1">
            <h5 class="card-title mb-3">{{ dataSquidex?.[1]?.items?.[3]?.text1 }}</h5>
            <h4>{{ dataSquidex?.[1]?.items?.[3]?.text2 }}</h4>
          </div>
          <LoaderTextLittleCardComponent v-else></LoaderTextLittleCardComponent>
        </div>
      </div>
    </div>
  </div>
  <div class="position-relative d-xl-none">
    <div class="mb-5">
      <RichTextComponent :text="dataSquidex?.[0]?.textContent"></RichTextComponent>
    </div>

    <div class="timeline">
      <div class="timeline-item" @click="$emit('scroll', 'beforeStart')">
        <div class="timeline-left">
          <div class="blue-circle">1</div>
        </div>

        <div class="card card-transparent text-start">
          <h5 class="card-title mb-3">{{ dataSquidex?.[1]?.items?.[0]?.text1 }}</h5>
          <h4>{{ dataSquidex?.[1]?.items?.[0]?.text2 }}</h4>
        </div>
      </div>
      <div class="timeline-item" @click="$emit('scroll', 'craObligation')">
        <div class="timeline-left">
          <div class="blue-circle">2</div>
        </div>

        <div class="card-transparent text-start">
          <h5 class="card-title mb-3">{{ dataSquidex?.[1]?.items?.[1]?.text1 }}</h5>
          <h4>{{ dataSquidex?.[1]?.items?.[1]?.text2 }}</h4>
        </div>
      </div>
      <div class="timeline-item" @click="$emit('scroll', 'whatYouHaveToDo')">
        <div class="timeline-left">
          <div class="blue-circle">3</div>
        </div>

        <div class="card-transparent text-start">
          <h5 class="card-title mb-3">{{ dataSquidex?.[1]?.items?.[2]?.text1 }}</h5>
          <h4>{{ dataSquidex?.[1]?.items?.[2]?.text2 }}</h4>
        </div>
      </div>
      <div class="timeline-item" @click="$emit('scroll', 'useTools')">
        <div class="timeline-left">
          <div class="blue-circle">4</div>
        </div>

        <div class="card-transparent text-start">
          <h5 class="card-title mb-3">{{ dataSquidex?.[1]?.items?.[3]?.text1 }}</h5>
          <h4>{{ dataSquidex?.[1]?.items?.[3]?.text2 }}</h4>
        </div>
      </div>
      <div class="timeline-item" @click="$emit('scroll', 'whyMatter')">
        <div class="timeline-left">
          <div class="blue-circle">5</div>
        </div>

        <div class="card-transparent text-start">
          <h5 class="card-title mb-3">{{ dataSquidex?.[1]?.items?.[4]?.text1 }}</h5>
          <h4>{{ dataSquidex?.[1]?.items?.[4]?.text2 }}</h4>
        </div>
      </div>
      <div class="timeline-item" @click="$emit('scroll', 'expectedOutput')">
        <div class="timeline-left">
          <div class="blue-circle">6</div>
        </div>

        <div class="card-transparent text-start">
          <h5 class="card-title mb-3">{{ dataSquidex?.[1]?.items?.[5]?.text1 }}</h5>
          <h4>{{ dataSquidex?.[1]?.items?.[5]?.text2 }}</h4>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import RichTextComponent from '@/components/RichTextComponent.vue'
import LoaderTextLittleCardComponent from '../loaders/LoaderTextLittleCardComponent.vue'
export default {
  name: '',
  components: {
    RichTextComponent,
    LoaderTextLittleCardComponent,
  },
  emits: ['scroll'],
  props: {
    img: null,
    title: null,
    dataSquidex: null,
  },

  data() {
    return {}
  },
  mounted() {
    const reveals = Array.from(document.querySelectorAll('.reveal'))
    // sort by number from circle
    const sortedReveals = reveals.sort((a, b) => {
      const aNumber = Number(a.querySelector('.blue-circle').textContent)
      const bNumber = Number(b.querySelector('.blue-circle').textContent)
      return aNumber - bNumber
    })

    const observer = new IntersectionObserver(
      (entries) => {
        const entry = entries[0]

        if (entry.isIntersecting) {
          sortedReveals.forEach((el, index) => {
            setTimeout(() => {
              el.classList.add('show')
            }, index * 200)
          })

          observer.disconnect()
        }
      },
      {
        threshold: 0.2,
      },
    )

    if (reveals.length) {
      observer.observe(reveals[0])
    }
  },
}
</script>
<style scoped>
.bg-form {
  background-image: url('@/assets/images/blue-diagram.png');
  background-repeat: no-repeat;
  height: 700px;
  background-position: center center;
}
.card-transparent {
  width: 280px;
  padding: 16px;
  position: relative;
  background: linear-gradient(
    89.97deg,
    rgba(235, 235, 235, 0.16) 0.66%,
    rgba(235, 235, 235, 0) 101.86%
  );
  border-radius: 16px;
  border: 10px;
  box-shadow: 0px 2px 12px 0px #0000001f;
  transition: all 0.3s ease;
  flex: 1;
}
.card-transparent::before {
  content: '';
  position: absolute;
  inset: 0;
  border-radius: 16px;
  padding: 1px;

  mask:
    linear-gradient(#000000 0 0) content-box,
    linear-gradient(#ffffff 0 0);
  mask-composite: exclude;
  transition: all 0.3s;
  cursor: pointer;
}
.card-title {
  font-size: 24px;
  color: var(--neutral-800);
  font-weight: 600;
}

.me-145-px {
  margin-right: 145px;
}
.me-290-px {
  margin-right: 290px;
}
.ms-145-px {
  margin-left: 145px;
}
.ms-290-px {
  margin-left: 290px;
}
.centered-text {
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
}
.card-transparent:hover {
  background: #ffffff;
  box-shadow: 0px 2px 12px 0px #0000001f;
}
.blue-circle {
  width: 40px;
  height: 40px;
  border: 2px solid #ffffff;
  background: linear-gradient(138.2deg, #1f82be 0%, #0a4a71 100%);
  border-radius: 50%;
  font-size: 16px;
  font-weight: 600;
  color: #ffffff;
  display: flex;
  align-items: center;
  justify-content: center;
  box-shadow: 1px 1px 7.5px 0px #0c3c5a4d;
}

.reveal {
  opacity: 0;
  transition: all 0.6s ease;
}

.reveal.show {
  opacity: 1;
  transform: translateY(0);
}
.delay-1 {
  transform: translateX(-40px);
}
.delay-2 {
  transform: translateX(40px);
}
.delay-3 {
  transform: translateX(40px);
}
.delay-4 {
  transform: translateX(40px);
}
.delay-5 {
  transform: translateX(-40px);
}
.delay-6 {
  transform: translateX(-40px);
}

@media (min-width: 1200px) {
  .card-transparent {
    max-width: 280px;
  }
  .card-transparent {
    padding: 24px;
  }
}

.timeline {
  position: relative;
}
.timeline::after {
  content: '';
  position: absolute;
      top: 48px;
    bottom: 53px;
  left: 30px;
  width: 2px;

  background: repeating-linear-gradient(
    to bottom,
    #0168A366 0px,
    #0168A366 8px,
    transparent 8px,
    transparent 18px
  ); 
}


@media (min-width: 768px) {
  .timeline::after {
    top: 35px; 
    bottom: 35px;
    left: 40px; 
  }
}

.timeline-left {
  display: flex;
  flex-direction: column;
  align-items: center;
  flex-shrink: 0;
  position: relative;
  width: 60px;
  justify-content: center;
  z-index: 2;
}

@media (min-width: 768px) {
  .timeline-left {
    width: 80px;
  }
}

.timeline-item {
  display: flex;
  align-items: center;
  gap: 12px;
  position: relative;
  margin-bottom: 40px;
}

.timeline-item:last-child {
  margin-bottom: 0; 
}

@media (min-width: 768px) {
  .timeline-item {
    gap: 30px;
  }
}
.interior-padding :deep(.richtext) p {
  padding: 0px 80px;
}
@media (min-width: 768px) {
  .blue-circle {
    width: 70px;
    height: 70px;
    font-size: 36px;
  }

 
}

</style>
