import { useSiteSettings } from '../hooks/useSiteSettings'

interface SiteLogoProps {
  className?: string
  style?: React.CSSProperties
  width?: number
  height?: number
}

export function SiteLogo({ className, style, width = 40, height = 40 }: SiteLogoProps) {
  const { settings } = useSiteSettings()

  if (settings.SiteLogoSvg) {
    return (
      <img 
        src={settings.SiteLogoSvg} 
        alt="CookGen" 
        className={className}
        style={{ 
          width: `${width}px`, 
          height: `${height}px`,
          ...style 
        }}
      />
    )
  }

  // Если лого не загружено, ничего не отображаем
  return null
}
