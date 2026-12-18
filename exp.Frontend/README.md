# OCCTET — Frontend

The web client for the OCCTET survey platform (cyber-resilience / CRA assessments). A single-page
application built with **Vue 3** and **Vite**. It talks to the [OCCTET .NET API](../README.md) for
survey data and authentication, and pulls page content (copy, translations, breadcrumbs) from the
**Squidex** headless CMS via GraphQL.

## Tech stack

| Area          | Choice                                                        |
| ------------- | ------------------------------------------------------------- |
| Framework     | Vue 3.5 (Options API), Vite 6                                 |
| State         | Vuex 4                                                        |
| Routing       | Vue Router 4 (lazy-loaded, layout-based)                      |
| HTTP          | Axios (single configured instance with JWT + refresh)         |
| Realtime      | `@microsoft/signalr` (AI assistant streaming)                 |
| Forms         | vee-validate + yup                                            |
| Charts        | ApexCharts, ECharts                                           |
| UI / UX       | Bootstrap 5, SweetAlert2, vue-multiselect, vue3-carousel      |
| Security      | vue-dompurify-html, vue-recaptcha-v3                          |

## Prerequisites

- **Node.js 18+** and npm
- A running instance of the [OCCTET .NET API](../README.md) (the dev server proxies to it)

## Getting started

```sh
npm install
npm run dev
```

The dev server (Vite) runs on `http://localhost:5173` by default and **proxies** `/api` and `/hubs`
to the backend at `https://localhost:7260` (see `vite.config.js`). Start the backend first, or API
calls will fail.

## Environment variables

Create a `.env` file in this folder (an example is committed). Variables are exposed to the app via
`import.meta.env` and **must** be prefixed with `VITE_`:

| Variable                      | Description                                              | Example (dev) |
| ----------------------------- | ------------------------------------------------------- | ------------- |
| `VITE_BASE_URL`               | Base URL Axios prepends to requests                     | `/`           |
| `VITE_FIRST_SURVEY_ID`        | ID of the introductory "first survey"                   | `3`           |
| `VITE_GOOGLE_RECAPCHA_PUBLIC` | Google reCAPTCHA v3 **site** (public) key               | `6Lc...`      |

`.env.production` holds the production values (there, `VITE_BASE_URL` is `/api/`). Never put secret
keys here — anything in a `VITE_` variable ships to the browser.

## Scripts

| Command           | What it does                                        |
| ----------------- | --------------------------------------------------- |
| `npm run dev`     | Start the Vite dev server with hot-reload           |
| `npm run build`   | Production build to `dist/`                          |
| `npm run preview` | Serve the production build locally                  |
| `npm run format`  | Format `src/` with Prettier                         |

## Project structure

```
src/
├── main.js            App bootstrap; registers global plugins/directives
├── App.vue            Root component
├── router/            Routes + navigation guards (auth/role/access-code)
├── store/             Vuex stores — vuex.js (user/UI) and oxi.js (AI assistant)
├── axios/             Configured Axios instance (JWT injection + 401 refresh flow)
├── services/          token.service.js (auth token storage)
├── graphs/            GraphQL query builders for Squidex CMS content
├── views/             Page components, grouped by layout:
│   ├── PublicLayout/      Public marketing/info pages
│   ├── AuthLayout/        Login / password reset
│   └── DashboardLayout/   Authenticated app (surveys, companies, users, reports)
├── components/        Reusable + feature components (Modals, Loaders, Survey, Reports…)
├── utils/             Helpers (i18n cookie, locale flattening, toasts, image URLs)
├── directives/        Custom directives (e.g. v-scroll-animate)
├── plugins/           Plugin registration (reCAPTCHA)
├── localStorage/      Small localStorage wrappers (access code)
└── assets/            Styles and static assets
```

### How things fit together

- **API access** goes through the single Axios instance in `axios/axios-config.js`. It attaches the
  JWT on every request and, on a `401`, transparently calls `/api/Auth/refresh-token` and retries —
  queuing concurrent requests while the refresh is in flight.
- **Auth tokens** are stored/read via `services/token.service.js`.
- **CMS content** is fetched by POSTing GraphQL queries (from `graphs/`) to
  `/api/Squidex/postGraphQLAsync`, then flattened for the active language with
  `utils.removeLocaleDeep(...)`. The current language comes from a cookie (`utils.getCookie()`).
- **The AI assistant ("Oxi")** streams responses over SignalR at `/hubs/assistant`. Because browsers
  can't set an `Authorization` header on the WebSocket handshake, the JWT is passed as a query-string
  `access_token`.
- **Routing** uses nested layouts and a global `beforeEach` guard that enforces authentication, roles,
  and survey access codes.

## Building for production

```sh
npm run build
```

Outputs static assets to `dist/`, ready to be served behind the API (production `VITE_BASE_URL` is
`/api/`). The build is deployed independently of the .NET solution.

## Recommended IDE setup

[VS Code](https://code.visualstudio.com/) + the [Vue (Official / Volar)](https://marketplace.visualstudio.com/items?itemName=Vue.volar)
extension (disable Vetur if installed).

## Roadmap / known debt

See [`IMPROVEMENTS.md`](./IMPROVEMENTS.md) for a prioritized backlog of planned frontend improvements.
