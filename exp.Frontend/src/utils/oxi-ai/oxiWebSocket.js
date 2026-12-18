import * as signalR from '@microsoft/signalr'
import token from '@/services/token.service'
import axios from 'axios'
import router from '@/router'
import store from '@/store/vuex'

const baseURL = import.meta.env.VITE_BASE_URL

const oxiWebSocket = {
  connection: null,

  async connect(onChunkCallback, onErrorCallback = false) {
    if (this.connection && this.connection.state === signalR.HubConnectionState.Connected) {
      return
    }

    const tokenValue = token.getJwtToken()

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(`/hubs/assistant`, {
        accessTokenFactory: () => tokenValue,
      })
      .withAutomaticReconnect()
      .build()

    this.connection.on('ReceiveChunk', (chunk) => {
      if (typeof onChunkCallback === 'function') {
        onChunkCallback(chunk)
      }
    })

    try {
      await this.connection.start()
    } catch (error) {
      if (error?.message?.includes('401') && !onErrorCallback) {
        await refreshToken(onChunkCallback)
      }
    }
  },

  stream(method, onChunkCallback, onCompleteCallback, ...args) {
    if (!this.connection || this.connection.state !== signalR.HubConnectionState.Connected) {
      throw new Error('SignalR is not connected.')
    }

    this.connection.stream(method, ...args).subscribe({
      next: (chunk) => {
        if (typeof onChunkCallback === 'function') {
          onChunkCallback(chunk)
        }
      },
      complete: () => {
        if (typeof onCompleteCallback === 'function') {
          onCompleteCallback()
        }
      },
      error: (err) => {
        console.error('Stream error:', err)
      },
    })
  },

  // async invoke(method, ...args) {
  //   if (!this.connection || this.connection.state !== signalR.HubConnectionState.Connected) {
  //     throw new Error('SignalR is not connected.')
  //   }
  //   return this.connection.invoke(method, ...args)
  // },

  stop() {
    if (this.connection && this.connection.state === signalR.HubConnectionState.Connected) {
      this.connection.stop()
    }
  },
}

const refreshToken = async (onChunkCallback) => {
  const tokens = {
    AccessToken: token.getJwtToken(),
    RefreshToken: token.getRefreshToken(),
  }

  await axios
    .post(baseURL + 'api/Auth/refresh-token', tokens)
    .then(async (response) => {
      token.setJwtToken(response.data.AccessToken)
      token.setRefreshToken(response.data.RefreshToken)
      store.commit('SET_LOADER', false)
      await oxiWebSocket.connect(onChunkCallback, true)
    })
    .catch((_error) => {
      handleAuthError(_error)
    })
}

const handleAuthError = (_error) => {
  if (_error?.config?.url?.includes('refresh-token')) {
    router.push({ name: 'home' })
    store.commit('SET_LOADER', false)
  }

  if (_error.response && _error.response.status === 401) {
    token.removeAuthTokens()
    router.push({ name: 'home' })
  }

  store.commit('SET_LOADER', false)
}

export { oxiWebSocket }
