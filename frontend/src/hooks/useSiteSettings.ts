import { useState, useEffect } from 'react'

interface SiteSettings {
  SiteLogoSvg?: string
  SiteFaviconSvg?: string
  SiteName?: string
  SiteDescription?: string
}

export function useSiteSettings() {
  const [settings, setSettings] = useState<SiteSettings>({})
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    fetchSiteSettings()
  }, [])

  const fetchSiteSettings = async () => {
    try {
      const response = await fetch('/api/admin/settings')
      if (response.ok) {
        const data = await response.json()
        setSettings(data.settings || {})
      }
    } catch (error) {
      console.error('Failed to fetch site settings:', error)
    } finally {
      setLoading(false)
    }
  }

  const updateFavicon = (url?: string) => {
    if (url) {
      // Удаляем существующие favicon
      const existingFavicons = document.querySelectorAll('link[rel*="icon"]')
      existingFavicons.forEach(favicon => favicon.remove())

      // Добавляем новый favicon
      const link = document.createElement('link')
      link.rel = 'icon'
      link.type = 'image/svg+xml'
      link.href = url
      document.head.appendChild(link)

      // Для совместимости с браузерами
      const linkIco = document.createElement('link')
      linkIco.rel = 'shortcut icon'
      linkIco.href = url
      document.head.appendChild(linkIco)
    }
  }

  const updatePageTitle = (siteName?: string) => {
    if (siteName) {
      document.title = `${siteName} — умный каталог рецептов`
    }
  }

  // Автоматически обновляем favicon и title при изменении настроек
  useEffect(() => {
    if (!loading) {
      updateFavicon(settings.SiteFaviconSvg)
      updatePageTitle(settings.SiteName)
    }
  }, [settings, loading])

  return { settings, loading, refetch: fetchSiteSettings }
}
