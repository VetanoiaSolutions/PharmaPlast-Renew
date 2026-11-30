import i18n from 'i18next'
import { initReactI18next } from 'react-i18next'
import en from './en'
import ar from './ar'
import { homeLocales } from './homeLocales'

// Interface text only. Product and category content comes from the API in both languages (see useLocalized).
void i18n.use(initReactI18next).init({
  resources: {
    en: { translation: en },
    ar: { translation: ar },
    ...Object.fromEntries(Object.entries(homeLocales).map(([code, translation]) => [code, { translation }])),
  },
  lng: 'en',
  fallbackLng: 'en',
  interpolation: { escapeValue: false },   // React already escapes
})

export default i18n
