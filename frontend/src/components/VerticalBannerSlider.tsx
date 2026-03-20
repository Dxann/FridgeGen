import { useState, useEffect } from 'react'
import { apiGet } from '../api/client'

type Banner = { id: string; imageUrl: string; redirectUrl: string }

export function VerticalBannerSlider() {
  const [banners, setBanners] = useState<Banner[]>([])
  const [currentIndex, setCurrentIndex] = useState(0)
  
  useEffect(() => {
    apiGet<Banner[]>('/banners').then(setBanners).catch(() => setBanners([]))
  }, [])
  
  useEffect(() => {
    if (banners.length <= 1) return
    const interval = setInterval(() => {
      setCurrentIndex(prev => (prev + 1) % banners.length)
    }, 4000)
    return () => clearInterval(interval)
  }, [banners.length])
  
  if (!banners.length) return null
  
  const handleBannerClick = (redirectUrl: string) => {
    window.open(redirectUrl, '_blank', 'noopener,noreferrer')
  }
  
  return (
    <div style={{
      width: '100%',
      maxWidth: '200px',
      margin: '0 auto',
      position: 'relative',
      display: 'flex',
      flexDirection: 'column',
      alignItems: 'center'
    }}>
      <div style={{
        position: 'relative',
        width: '100%',
        aspectRatio: '2/3',
        borderRadius: '12px',
        overflow: 'hidden',
        cursor: 'pointer',
        transition: 'transform 0.3s ease'
      }}
      onClick={() => handleBannerClick(banners[currentIndex].redirectUrl)}
      onMouseEnter={(e) => {
        e.currentTarget.style.transform = 'scale(1.02)'
      }}
      onMouseLeave={(e) => {
        e.currentTarget.style.transform = 'scale(1)'
      }}
      >
        <img
          src={banners[currentIndex].imageUrl}
          alt={`Баннер ${currentIndex + 1}`}
          style={{
            width: '100%',
            height: '100%',
            objectFit: 'cover'
          }}
        />
      </div>
      
      {banners.length > 1 && (
        <div style={{
          display: 'flex',
          justifyContent: 'center',
          gap: '6px',
          marginTop: '12px'
        }}>
          {banners.map((_, index) => (
            <button
              key={index}
              onClick={() => setCurrentIndex(index)}
              style={{
                width: '8px',
                height: '8px',
                borderRadius: '50%',
                border: 'none',
                background: index === currentIndex 
                  ? 'var(--gradient-start)' 
                  : 'rgba(0, 0, 0, 0.2)',
                cursor: 'pointer',
                transition: 'all 0.3s ease'
              }}
              aria-label={`Перейти к баннеру ${index + 1}`}
            />
          ))}
        </div>
      )}
    </div>
  )
}
