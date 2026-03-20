import { ReactNode } from 'react'
import { useSiteSettings } from '../hooks/useSiteSettings'

interface SiteSettingsProviderProps {
  children: ReactNode
}

export function SiteSettingsProvider({ children }: SiteSettingsProviderProps) {
  useSiteSettings() // Загружаем настройки при инициализации

  return <>{children}</>
}
