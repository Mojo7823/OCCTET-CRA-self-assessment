<template>
  <div class="row z-index-row">
    <div class="col-12 col-xl-6 col-xxl ">
      <div class="card">
        <div class="description">
          <div class="line line-1"></div>
          <div class="line line-2"></div>
        </div>
        <div class="btns">
          <div class="btn btn-1"></div>
          <div class="btn btn-2"></div>
        </div>
      </div>
    </div>
    <div class="col-12 col-xxl-6 position-relative">
      <div class="card position">
        <div class="btns justify-content-center justify-content-lg-end gap-5">
          <div class="btn btn-3"></div>
          <div class="btn btn-4"></div>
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
.z-index-row {
  position: relative;
  z-index: 1;
}
body {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 100vh;
}
.card {
  max-width: 100%;
  width: 100%;
  background: transparent;
  border-radius: 10px;
  border: none;
}
.description .line {
  background: #d9d9d9;
  border-radius: 10px;
  height: 13px;
  margin: 10px 0;
  overflow: hidden;
  position: relative;
  opacity: 0.3;
}
.description .line-1 {
  height: 120px;
  width: calc(100% - 15%);
  margin-bottom: 28px;
}
.description .line-2 {
  height: 58px;
  margin-bottom: 64px;
}

.card .btns {
  display: flex;
}
.card .btns .btn {
  height: 48px;
  width: 100%;
  background: #d9d9d9;
  border-radius: 8px;
  position: relative;
  overflow: hidden;
  opacity: 0.3;
}
.btns .btn-1 {
  margin-right: 8px;
  width: calc(100% - 15%);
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

.position {
  position: absolute;
  bottom: -140px;
  z-index: 10;
  right: 0px;
}

.position .btns .btn {
  height: 90px;
  width: 200px;
}

@media (min-width: 576px) {
  .position {
    bottom: -80px;
  }
}
@media (min-width: 1200px) {
  .position {
    bottom: -130px;
  }
}
</style>
