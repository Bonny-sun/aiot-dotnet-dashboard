import { createRouter, createWebHistory } from "vue-router"
import DashboardView from "../views/DashboardView.vue"

// Only one route today. Using the router from the start (rather than a
// single hardcoded App.vue) means adding a second view later — an
// anomalies page, say — is a new route entry, not a restructure.
const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: "/", name: "dashboard", component: DashboardView },
  ],
})

export default router
