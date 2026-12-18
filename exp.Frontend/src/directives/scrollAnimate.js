export default {
  mounted(el, binding) {
    const animationClass = binding.value || 'scroll-animate-default'
    el.classList.add('scroll-hidden')

    const observer = new IntersectionObserver(([entry]) => {
      if (entry.isIntersecting) {
        el.classList.add(animationClass)
        observer.disconnect()
      }
    })

    observer.observe(el)
  }
}