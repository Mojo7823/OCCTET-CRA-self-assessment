import { oxiWebSocket } from './oxiWebSocket'

const oxiUtils = {
  response: '',
  callback: null,

  async Generate(prompt, onChunkCallback) {
    this.response = ''
    this.callback = onChunkCallback

    await oxiWebSocket.connect()

    return new Promise((resolve) => {
      oxiWebSocket.stream(
        'Stream',
        (chunk) => {
          onChunkCallback(chunk)
        },
        () => {
          resolve(this.response)
        },
        prompt,
      )
    })
  },

  Abort() {
    oxiWebSocket.stop()
  },
}

export default oxiUtils
