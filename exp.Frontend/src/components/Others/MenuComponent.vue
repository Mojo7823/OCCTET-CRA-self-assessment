<template>
  <div class="top-menu px-5" :class="[{ scrolled: isScrolled }]">
    <img
      @click="GoToHomePage()"
      class="logo-occtet-big-screen"
      src="@/assets/images/logo-small.svg"
      alt="logo-occtet"
    />
    <div class="container flex-between-center">
      <menu v-if="$route.name == 'home'">
        <img class="logo-occtet" src="@/assets/images/logo-small.svg" alt="logo-occtet" />
        <div v-for="(item, index) in menuItems">
          <button
            type="button"
            v-if="!['/tools', '/cra-requirements'].includes(item.id)"
            :key="item.id"
            @click="$emit('scroll', item.id)"
            :class="{ active: activeSection === item.id }"
          >
            {{ item.title }}
          </button>
          <router-link v-else :to="item.id" :class="{ active: $route.path === item.id }">
            {{ item.title }}
          </router-link>
        </div>
      </menu>
      <menu v-else>
        <img class="logo-occtet" src="@/assets/images/logo-small.svg" alt="logo-occtet" />
        <div v-for="(item, index) in menuItems">
          <button
            v-if="!['/tools', '/cra-requirements'].includes(item.id)"
            type="button"
            :key="item.id"
            @click="GoToHomePage(item.id)"
            :class="{ active: activeSection === item.id }"
          >
            {{ item.title }}
          </button>
          <router-link v-else :to="item.id" :class="{ active: $route.path === item.id }">
            {{ item.title }}
          </router-link>
        </div>
      </menu>
      <!-- <LanguageDropdownComponent
        :activeDefault="this.$store.state.user?.UserRoles?.includes('Admin') ? true : false"
      ></LanguageDropdownComponent> -->
    </div>
    <a class="btn btn-menu-action me-3" :href="actionButton1.link" target="_blank">
      {{ actionButton1.name }}
    </a>
    <LanguageDropdownComponent
      :activeDefault="$store.state.user?.UserRoles?.includes('Admin') ? true : false"
    ></LanguageDropdownComponent>
  </div>
  <div
    class="d-none-desktop"
    :class="{ open: showMobileMenu, scrolled: isScrolled || showMobileMenu }"
  >
    <div class="header-mobile">
      <img src="@/assets/images/logo-small.svg" alt="logo-occtet" />
      <div class="flex gap-3">
        <a class="btn btn-menu-action p-2 py-1" :href="actionButton1.link" target="_blank">
          {{ actionButton1.name }}
        </a>
        <LanguageDropdownComponent
          :activeDefault="this.$store.state.user?.UserRoles?.includes('Admin') ? true : false"
        ></LanguageDropdownComponent>
        <div class="menu-bars" @click="showMobileMenu = !showMobileMenu">
          <img src="@/assets/images/menu-bar.png" class="bar-1" />
          <img src="@/assets/images/menu-bar.png" class="bar-2" />
          <img src="@/assets/images/menu-bar.png" class="bar-3" />
        </div>
      </div>
    </div>
    <div class="items-mobile" v-if="$route.name == 'home'">
      <div v-for="(item, index) in menuItems">
        <button
          type="button"
          v-if="!['/tools', '/cra-requirements'].includes(item.id)"
          :key="item.id"
          @click="($emit('scroll-mobile', item.id), (showMobileMenu = !showMobileMenu))"
          :class="{ active: activeSection === item.id }"
        >
          {{ item.title }}
        </button>
        <router-link v-else :to="item.id" :class="{ active: $route.path === item.id }">
          {{ item.title }}
        </router-link>
      </div>
    </div>
    <div class="items-mobile" v-else>
      <div v-for="(item, index) in menuItems">
        <button
          type="button"
          v-if="!['/tools', '/cra-requirements'].includes(item.id)"
          :key="item.id"
          @click="GoToHomePage(item.id)"
          :class="{ active: activeSection === item.id }"
        >
          {{ item.title }}
        </button>
        <router-link v-else :to="item.id" :class="{ active: $route.path === item.id }">
          {{ item.title }}
        </router-link>
      </div>
    </div>
  </div>
</template>
<script>
import { getNavigationQuery } from '@/graphs/navigationGraph'
import LanguageDropdownComponent from './LanguageDropdownComponent.vue'
export default {
  name: '',
  emits: ['scroll', 'scroll-mobile'],
  data() {
    return {
      dataSquidex: null,
      showMobileMenu: false,
      isScrolled: false,
      activeSection: null,
      menuItems: [],
      loaders: {},
      actionButton1: {},
    }
  },
  components: {
    LanguageDropdownComponent,
  },
  mounted() {
    window.addEventListener('scroll', this.HandleScrollMenu)
    window.addEventListener('scroll', this.OnScrollSections)
    this.OnScrollSections()
  },
  beforeUnmount() {
    window.removeEventListener('scroll', this.HandleScrollMenu)
    window.removeEventListener('scroll', this.OnScrollSections)
  },
  methods: {
    GoToHomePage(region) {
      if (region) {
        this.$router.push(`/#${region}`)
      } else {
        this.$router.push(`/`)
      }
    },
    async GetMenuItems() {
      const lang = this.$utils.getCookie()

      const query = getNavigationQuery(lang)
      this.loaders.isSquidexDataLoaded = false
      await this.$axios
        .post(`/api/Squidex/postGraphQLAsync`, query)
        .then((response) => {
          let raw = response.data?.data?.findNavigationSingleton?.data?.items
          //remove language
          let cleanData = this.$utils.removeLocaleDeep(raw, lang)
          this.menuItems = cleanData
          // recompute the active section once items + DOM are ready so the
          // correct section is highlighted on initial load without scrolling
          this.$nextTick(() => this.OnScrollSections())

          raw = response.data?.data?.findNavigationSingleton?.data?.actionButton1
          //remove language
          cleanData = this.$utils.removeLocaleDeep(raw, lang)
          this.actionButton1 = cleanData

          this.loaders.isSquidexDataLoaded = true
        })
        .catch((error) => {
          this.loaders.isSquidexDataLoaded = true
          this.$utils.ToastNotifySomethingWentWrong()
        })
    },
    HandleScrollMenu() {
      this.isScrolled = window.scrollY > 0
    },
    OnScrollSections() {
      const scrollPos = window.scrollY + window.innerHeight / 2
      for (const item of this.menuItems) {
        const el = document.getElementById(item.id)
        if (el) {
          const top = el.offsetTop
          const bottom = top + el.offsetHeight
          if (scrollPos >= top && scrollPos <= bottom) {
            this.activeSection = item.id
            break
          }
        }
      }
    },
  },
  created() {
    this.GetMenuItems()
  },
}
</script>
<style scoped>
.btn-menu-action {
  border-radius: 6px;
  padding: 8px 16px;
  background-color: white;
  font-family: Roboto Condensed;
  font-weight: 500;
  font-size: 14px;
  color: var(--neutral-900);
  white-space: nowrap;
}
a {
  color: var(--neutral-500);
}
.top-menu {
  height: 88px;
  width: 100%;
  display: none;
  align-items: center;
  position: absolute;
  top: 0;
  z-index: 10;
  background-color: transparent;
  transition:
    background-color 0.3s ease,
    position 0.3s ease;
}

.top-menu.scrolled {
  position: fixed;
  background-color: #00304c;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}

.header-mobile {
  height: 68px;
  width: 100%;
  display: flex;
  align-items: center;
  justify-content: space-between;
  position: absolute;
  top: 0px;
  z-index: 3;
  padding-left: 15px;
  padding-right: 15px;
  transition:
    width 0.5s ease,
    opacity 0.6s ease;
}

.logo-occtet-big-screen {
  display: none;
  position: absolute;
  cursor: pointer;
}
menu {
  display: flex;
  align-items: center;
  gap: 40px;
  padding: 0px;
}

menu button,
menu a {
  background-color: transparent;
  border: none;
  color: #ffffff;
  opacity: 60%;
  cursor: pointer;
  font-size: 14px;
  line-height: 110.00000000000001%;
  font-weight: 300;
  letter-spacing: 0.4px;
  text-decoration: none;
}

menu button.active,
menu a.active {
  color: white;
  opacity: 1;
  font-weight: 600;
}

.menu-bars {
  background: #ffffffcc;
  width: 36px;
  height: 36px;
  border-radius: 8px;
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  gap: 3px;
  cursor: pointer;
}

.menu-bars img {
  transition: 0.4s;
}
.open .bar-1 {
  -webkit-transform: rotate(-45deg) translate(-3px, 4px);
  transform: rotate(-45deg) translate(-3px, 4px);
}
.open .bar-2 {
  opacity: 0;
}
.open .bar-3 {
  -webkit-transform: rotate(45deg) translate(-3px, -4px);
  transform: rotate(45deg) translate(-3px, -4px);
}
.items-mobile {
  margin-top: 120px;
  display: flex;
  align-items: center;
  flex-direction: column;
  gap: 40px;
  z-index: 2;
  width: 100%;
  transition:
    width 0.5s ease,
    opacity 0.6s ease;
  opacity: 0;
  pointer-events: none;
}

.items-mobile button,
.items-mobile a {
  background-color: transparent;
  padding: none;
  border: none;
  color: var(--neutral-500);
  text-decoration: none;
}

.items-mobile button.active,
.items-mobile a.active {
  color: white;
  opacity: 1;
  font-weight: 600;
}

.open .items-mobile {
  opacity: 1;
  pointer-events: auto;
}

@media (min-width: 1690px) {
  .logo-occtet-big-screen {
    display: block;
  }
  .logo-occtet {
    display: none;
  }
}

.d-none-desktop {
  opacity: 1;
  height: 68px;
  width: 100%;
  display: flex;
  align-items: start;
  justify-content: space-between;
  position: absolute;
  top: 0px;
  z-index: 3;
  transition:
    height 0.5s ease,
    opacity 0.6s ease;
  background: transparent;
  position: fixed;
}
.d-none-desktop.open {
  height: 100vh;
  opacity: 1;
}

.d-none-desktop.scrolled {
  background: rgba(0, 51, 82, 0.9);
  position: fixed;
  backdrop-filter: blur(10px);
  -webkit-backdrop-filter: blur(10px);
}
@media (min-width: 1300px) {
  .top-menu {
    display: flex;
  }
  .d-none-desktop {
    display: none;
  }
}
</style>
