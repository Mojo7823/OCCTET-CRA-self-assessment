<template>
  <div class="container-lg p-se-20-px">
    <div class="first-registration-section">
      <img class="img-2" src="@/assets/images/register-deco-2.png" alt="" />
      <img class="img-3" src="@/assets/images/register-deco-3.png" alt="" />
      <div class="row">
        <div class="col-12 col-lg-6 text-wrapper">
          <div v-if="dataSquidex[1]?.textContent">
            <RichTextComponent :text="dataSquidex[1]?.textContent"></RichTextComponent>

            <button
              class="btn btn-light fit-content mt-3"
              type="button"
              @click="$emit('scroll', 'register')"
            >
              {{ dataSquidex[0]?.plainText }}
            </button>
          </div>
          <div v-else><LoaderFirstRegistrationComponent></LoaderFirstRegistrationComponent></div>
        </div>
        <div
          class="col-12 col-lg-6 d-flex align-items-center justify-content-end z-index-1 mt-4 mt-lg-0"
        >
          <iframe
            ref="ytPlayer"
            width="100%"
            height="400"
            :src="GetEmbedUrl(dataSquidex[2]?.videoLink)"
            title="YouTube video player"
            frameborder="0"
            allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
            allowfullscreen
            class="rounded shadow"
          ></iframe>
          <!-- <video
            ref="myVideo"
            :src="`https://www.youtube.com/watch?v=PZlQ6-h5hFs`"
            controls
            muted
            playsinline
            class="h-auto rounded shadow w-100"
          >
            {{ dataSquidex[3]?.message }}
          </video> -->
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import videoFile from '@/assets/videos/occtet-overview.mp4'
import RichTextComponent from '@/components/RichTextComponent.vue'
import LoaderFirstRegistrationComponent from '../loaders/LoaderFirstRegistrationComponent.vue'
export default {
  name: '',
  data() {
    return {
      videoSrc: videoFile,
    }
  },
  props: {
    dataSquidex: {
      type: Object,
      default: {},
    },
  },
  components: {
    RichTextComponent,
    LoaderFirstRegistrationComponent,
  },
  emits: ['scroll'],
  methods: {
    GetEmbedUrl(url) {
      if (!url) return ''
      const videoId = url.split('v=')[1]?.split('&')[0]
      return `https://www.youtube.com/embed/${videoId}?enablejsapi=1&mute=1`
    },
  },
  mounted() {
    const iframe = this.$refs.ytPlayer

    const observer = new IntersectionObserver(
      (entries) => {
        const entry = entries[0]

        if (!iframe) return

        if (entry.isIntersecting) {
          iframe.contentWindow.postMessage(
            JSON.stringify({
              event: 'command',
              func: 'playVideo',
            }),
            '*',
          )
        } else {
          iframe.contentWindow.postMessage(
            JSON.stringify({
              event: 'command',
              func: 'pauseVideo',
            }),
            '*',
          )
        }
      },
      { threshold: 0.5 },
    )

    observer.observe(iframe)
    // const video = this.$refs.myVideo
    // const observer = new IntersectionObserver(
    //   (entries) => {
    //     const entry = entries[0]
    //     if (entry.isIntersecting) {
    //       video.currentTime = 1
    //       video.play()
    //     } else {
    //       video.pause()
    //     }
    //   },
    //   {
    //     threshold: 0.5, // 50% of the video must be visible
    //   },
    // )
    // observer.observe(video)
  },
}
</script>
<style scoped>
.first-registration-section {
  background: linear-gradient(138.2deg, #1f82be 0%, #0a4a71 100%);
  padding: 20px;
  box-shadow: 0px 12px 64px 0px #64879e29;
  border-radius: 24px;
  position: relative;
}

.text-wrapper {
  display: flex;
  flex-direction: column;
  gap: 30px;
  color: #ffffff;
}

.img-1 {
  position: absolute;
  bottom: 0px;
  left: 0px;
  border-radius: 24px;
}
.img-3 {
  position: absolute;
  top: 0px;
  right: 0px;
  border-radius: 24px;
}
.img-2 {
  position: absolute;
  bottom: 0px;
  right: 0px;
  border-radius: 24px;
}
.title {
  font-size: 36px;
  font-family: 'Roboto Condensed';
  font-weight: 600 !important;
}

@media (min-width: 1200px) {
  .title {
    font-size: 48px;
  }
}

@media (min-width: 768px) {
  .first-registration-section {
    padding: 60px;
  }
}
</style>
