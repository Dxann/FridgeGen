import { useState, useEffect } from 'react'
import { apiGet } from '../api/client'

type Banner = { id: string; imageUrl: string; redirectUrl: string }

export function BannerSlider() {
  const [banners, setBanners] = useState<Banner[]>([])
  const [index, setIndex] = useState(0)
  
  useEffect(() => {
    apiGet<Banner[]>('/banners').then(setBanners).catch(() => setBanners([]))
  }, [])
  
  useEffect(() => {
    if (banners.length <= 1) return
    const t = setInterval(() => setIndex(i => (i + 1) % banners.length), 5000)
    return () => clearInterval(t)
  }, [banners.length])
  
  if (!banners.length) return null
  
  const b = banners[index]

  const prev = () => setIndex(i => (i - 1 + banners.length) % banners.length)
  const next = () => setIndex(i => (i + 1) % banners.length)

  return (
    <div style={{ 
      position: 'relative', 
      marginBottom: 24, 
      borderRadius: '12px', 
      overflow: 'hidden', 
      aspectRatio: '3/1', 
      maxHeight: 280,
      width: '100%',
      marginLeft: 'auto',
      marginRight: 'auto',
      touchAction: 'pan-y'
    }}>
      <a 
        href={b.redirectUrl} 
        target="_blank" 
        rel="noopener noreferrer" 
        onDragStart={(e) => e.preventDefault()}
        style={{ display: 'block', width: '100%', height: '100%' }}
      >
        <img 
          src={b.imageUrl} 
          alt="" 
          style={{ width: '100%', height: '100%', objectFit: 'cover', objectPosition: 'center' }} 
          draggable={false}
        />
      </a>

      {banners.length > 1 && (
        <>
          <button
            type="button"
            onClick={(e) => { e.preventDefault(); e.stopPropagation(); prev() }}
            aria-label="Предыдущий баннер"
            style={{
              position: 'absolute',
              left: 10,
              top: '50%',
              transform: 'translateY(-50%)',
              width: 44,
              height: 44,
              borderRadius: '50%',
              background: 'rgba(255,255,255,0.55)',
              border: '1px solid rgba(255,255,255,0.7)',
              cursor: 'pointer',
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
              backdropFilter: 'blur(6px)'
            }}
          >
            <span style={{ fontSize: 22, lineHeight: 1, color: 'rgba(0,0,0,0.65)' }}>‹</span>
          </button>

          <button
            type="button"
            onClick={(e) => { e.preventDefault(); e.stopPropagation(); next() }}
            aria-label="Следующий баннер"
            style={{
              position: 'absolute',
              right: 10,
              top: '50%',
              transform: 'translateY(-50%)',
              width: 44,
              height: 44,
              borderRadius: '50%',
              background: 'rgba(255,255,255,0.55)',
              border: '1px solid rgba(255,255,255,0.7)',
              cursor: 'pointer',
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
              backdropFilter: 'blur(6px)'
            }}
          >
            <span style={{ fontSize: 22, lineHeight: 1, color: 'rgba(0,0,0,0.65)' }}>›</span>
          </button>
        </>
      )}

      {banners.length > 1 && (
        <div style={{ 
          position: 'absolute', 
          bottom: 8, 
          left: '50%', 
          transform: 'translateX(-50%)', 
          display: 'flex', 
          gap: 6 
        }}>
          {banners.map((_, i) => (
            <button 
              key={i} 
              onClick={() => setIndex(i)} 
              style={{ 
                width: 8, 
                height: 8, 
                borderRadius: '50%', 
                background: i === index ? '#6366f1' : 'rgba(255,255,255,0.5)',
                border: 'none',
                cursor: 'pointer'
              }} 
              aria-label={'Баннер ' + (i + 1)} 
            />
          ))}
        </div>
      )}
    </div>
  )
}
