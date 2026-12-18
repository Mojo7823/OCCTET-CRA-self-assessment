<template>
  <div class="row">
    <div class="col-12 col-md-6">
      <div class="card d-none d-md-block">
        <div class="description">
          <div class="line line-1 mb-4"></div>
          <div class="line line-2 "></div>
          <div class="line line-2"></div>
          <div class="line line-2"></div>
          <div class="line line-2"></div>
          <div class="line line-3 mt-4"></div>
        </div>
      </div>
    </div>
    <div class="col-12 col-md-6">
      <div class="card h-100">
        <div class="description h-100">
          <div class="line line-4"></div>
         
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
  width: calc(100% - 15%);
}
.description .line-3 {
  width: calc(100% - 40%);
}
.description .line-4 {
  height: 100%;
  min-height: 200px;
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
