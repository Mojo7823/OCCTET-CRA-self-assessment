<template>
  <div class="description">
    <div class="line line-2 my-4"></div>
  </div>
  <div class="row" v-for="x in 3">
    <div class="col" v-for="x in 2">
      <div class="card">
        <div class="description">
          <div class="line line-2"></div>
          <div class="line line-1"></div>
        </div>
      </div>
    </div>
  </div>
  <div>
    <div class="card">
      <div class="description">
        <div class="line line-2"></div>
        <div class="line line-1"></div>
      </div>
    </div>
    <hr />
  </div>
  <div class="row mt-3">
    <div class="col" v-for="x in 3">
      <div class="card">
        <div class="description">
          <div class="line line-2"></div>
          <div class="line line-1"></div>
        </div>
      </div>
    </div>
  </div>
  <div class="description">
    <div class="line line-2"></div>
    <div class="line line-1"></div>
  </div>
  <div class="card my-3">
    <div class="btns d-flex justify-content-end">
      <div class="btn btn-1"></div>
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
body {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 100vh;
}

.card {
  width: 100%;
  background: transparent;
  padding: 00px;
  border-radius: 0px;
  border: none;
  padding: 0px;
  border-radius: 16px;
}

.description .line {
  background: #d9d9d9;
  border-radius: 10px;
  height: 13px;
  margin: 10px 0;
  overflow: hidden;
  position: relative;
  opacity: 0.4;
  height: 30px;
}
.description .line-1 {
  height: 40px;
}
.description .line-2 {
  height: 12px;
  width: 70px;
}
.description .line-3 {
  width: 100%;
}

.card .btns .btn {
  width: 100%;
  background: #d9d9d9;
  border-radius: 25px;
  position: relative;
  overflow: hidden;
}
.btns .btn-1 {
  height: 45px;
  width: 200px!important;
  border-radius: 8px !important;
}
.btns .btn-2 {
  width: 30px;
  height: 30px;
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
</style>
