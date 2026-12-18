<template>
  <div class="card-white">
    <img :src="img" alt="" />
    <h5 class="title">{{ title }}</h5>
  </div>
</template>
<script>
export default {
  name: '',
  props: {
    img: null,
    title: null,
  },
  data() {
    return {}
  },
}
</script>
<style scoped>
.card-white {
  background-color: #ffffff;
  border: none;
  box-shadow: 1px 2px 10px 0px #0000001a;
  border-radius: 16px;
  padding: 16px 16px;
  display: flex;
  align-items: center;
  width: fit-content;
  justify-content: center;
}
.card-white img {
  width: 28px;
  height: 28px;
}
.title {
  font-weight: 600;
  margin-left: 16px;
  font-size: 16px;
  color: var(--neutral-800);
}

@media (min-width: 768px) {
  .card-white {
    padding: 20px 30px;
  }
  .title {
    font-size: 20px;
  }
}
</style>
