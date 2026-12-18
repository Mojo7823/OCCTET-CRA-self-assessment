<template>
  <div class="card">
    <div class="row">
      <div class="col-12 col-xl-5">
        <div class="description">
          <div class="line"></div>
          <div class="line"></div>
          <div class="line"></div>
          <div class="line"></div>
          <div class="line"></div>
          <div class="line"></div>
          <div class="line"></div>
          <div class="line"></div>
        </div>
      </div>
      <div class="col-12 col-xl d-flex justify-content-center align-items-center mt-5 mt-xl-0">
        <div class="header">
          <div class="img"></div>
        </div>
      </div>
      <div class="col-12 col-xl-5">
        <div class="description d-flex justify-content-end">
          <div class="line line-img"></div>
        </div>
        <div class="header d-flex justify-content-center">
          <div class="img graph"></div>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
export default {
  name: '',
  data() {
    return {}
  },
}
</script>
<style scoped>
.card {
  border: none;
}
.header .img {
  height: 120px;
  width: 120px;
  background: #d9d9d9;
  border-radius: 50%;
  position: relative;
  overflow: hidden;
  opacity: 0.3;
}
.header .img.graph {
  height: 300px;
  width: 300px;
  background: #d9d9d9;
  border-radius: 50%;
  position: relative;
  overflow: hidden;
}
.header .details {
  margin-left: 20px;
}

.description .line {
  background: #d9d9d9;
  border-radius: 10px;
  height: 38px;
  margin-bottom: 10px;
  overflow: hidden;
  position: relative;
  width: 100%;
  opacity: 0.3;
}
.line-img {
  width: 100px !important;
}

.card .btns {
  display: flex;
}
.card .btns .btn {
  height: 45px;
  width: 100%;
  background: #d9d9d9;
  border-radius: 25px;
  position: relative;
  overflow: hidden;
}
.btns .btn-1 {
  margin-right: 8px;
}
.btns .btn-2 {
  margin-left: 8px;
}
.header .img::before,
.details span::before,
.description .line::before,
.btns .btn::before {
  position: absolute;
  content: '';
  height: 100%;
  width: 100%;
  background-image: linear-gradient(
    to right,
    #d9d9d9 0%,
    rgba(0, 0, 0, 0.07) 20%,
    #d9d9d9 40%,
    #d9d9d9 100%
  );
  background-repeat: no-repeat;
  background-size: 450px 400px;
  animation: shimmer 1s linear infinite;
}
.header .img::before {
  background-size: 650px 600px;
}
.details span::before {
  animation-delay: 0.2s;
}
.btns .btn-2::before {
  animation-delay: 0.22s;
}
@keyframes shimmer {
  0% {
    background-position: -450px 0;
  }
  100% {
    background-position: 450px 0;
  }
}
@media (min-width: 1200) {
  line {
    width: calc(100% - 15%);
  }
}
</style>
