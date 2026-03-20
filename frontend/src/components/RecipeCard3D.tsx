import { Link } from 'react-router-dom'
import { useState, useEffect } from 'react'
import { apiPost } from '../api/client'
import { useAuth } from '../hooks/useAuth'
import { useLocation } from 'react-router-dom'
import './RecipeCard3D.css'

type Recipe = {
  id: string
  title: string
  description: string
  cookingTimeMinutes: number
  caloriesPerServing?: number
  servingsCount: number
  status: number
  likesCount: number
  commentsCount: number
  viewsCount: number
  isLikedByCurrentUser: boolean
  isInFavorites: boolean
  imageUrls: string[]
  author: { id: string; userName: string; displayName?: string | null; avatarUrl?: string }
  isSubscribedToAuthor: boolean
  ingredientsCount: number
  ingredients?: { productId: string; productName: string; productIconUrl?: string; amount: string; productUnit: string }[]
  categoryName: string
}

export function RecipeCard3D({ recipe, height = 500 }: { recipe: Recipe; height?: number }) {
  const [imgIndex, setImgIndex] = useState(0)
  const [isFlipped, setIsFlipped] = useState(false)
  const [liked, setLiked] = useState(recipe.isLikedByCurrentUser)
  const [likesCount, setLikesCount] = useState(recipe.likesCount)
  const [fav, setFav] = useState(recipe.isInFavorites)
  const [subscribed, setSubscribed] = useState(recipe.isSubscribedToAuthor)
  const [hovered, setHovered] = useState(false)
  const [deleteOpen, setDeleteOpen] = useState(false)
  const [deleting, setDeleting] = useState(false)
  const { token, userId } = useAuth()
  const location = useLocation()
  const imgs = recipe.imageUrls.length ? recipe.imageUrls : ['/icons/placeholder-recipe.svg']
  const statusText = recipe.status === 0 ? 'На модерации' : recipe.status === 1 ? 'Опубликован' : 'Отклонён'
  const statusColor = recipe.status === 0 ? '#f59e0b' : recipe.status === 1 ? '#10b981' : '#ef4444'

  const showStatus = location.pathname.startsWith('/profile/') && !!userId && recipe.author.id === userId
  const canDelete = !!token && showStatus
  const canSubscribe = !!token && !!userId && recipe.author.id !== userId

  // Слушатели глобальных событий
  useEffect(() => {
    const handleLike = (e: CustomEvent) => {
      if (e.detail.recipeId === recipe.id) {
        setLiked(e.detail.liked)
        setLikesCount(e.detail.likesCount)
      }
    }

    const handleFavorite = (e: CustomEvent) => {
      if (e.detail.recipeId === recipe.id) {
        setFav(e.detail.favorited)
      }
    }

    window.addEventListener('recipe:liked', handleLike as EventListener)
    window.addEventListener('recipe:favorited', handleFavorite as EventListener)

    return () => {
      window.removeEventListener('recipe:liked', handleLike as EventListener)
      window.removeEventListener('recipe:favorited', handleFavorite as EventListener)
    }
  }, [recipe.id])

  const like = (e: React.MouseEvent) => { 
    e.preventDefault(); 
    if (!token) return; 
    fetch(`/api/recipes/${recipe.id}/like`, {
      method: 'POST',
      headers: { Authorization: 'Bearer ' + token }
    }).then(() => { 
      const newLiked = !liked;
      const newLikesCount = likesCount + (liked ? -1 : 1);
      setLiked(newLiked); 
      setLikesCount(newLikesCount);
      // Глобальное обновление
      window.dispatchEvent(new CustomEvent('recipe:liked', { 
        detail: { 
          recipeId: recipe.id, 
          liked: newLiked, 
          likesCount: newLikesCount
        } 
      }));
    }).catch(() => {}) 
  }

  const subscribe = (e: React.MouseEvent) => {
    e.preventDefault()
    e.stopPropagation()
    if (!token || !canSubscribe) return
    fetch(`/api/recipes/${recipe.id}/subscribe?authorId=${recipe.author.id}`, {
      method: 'POST',
      headers: { Authorization: 'Bearer ' + token }
    }).then(() => {
      setSubscribed(s => !s)
    }).catch(() => {})
  }
  
  const toggleFav = (e: React.MouseEvent) => { 
    e.preventDefault(); 
    if (!token) return; 
    fetch(`/api/recipes/${recipe.id}/favorite`, {
      method: 'POST',
      headers: { Authorization: 'Bearer ' + token }
    }).then(() => { 
      const newFav = !fav;
      setFav(newFav);
      // Глобальное обновление
      window.dispatchEvent(new CustomEvent('recipe:favorited', { 
        detail: { 
          recipeId: recipe.id, 
          favorited: newFav
        } 
      }));
    }).catch(() => {}) 
  }

  const confirmDelete = async () => {
    if (!token) return
    setDeleting(true)
    try {
      const res = await fetch('/api/recipes/' + recipe.id, {
        method: 'DELETE',
        headers: { Authorization: 'Bearer ' + token }
      })
      if (!res.ok) {
        const data = await res.json().catch(() => ({})) as { error?: string }
        throw new Error(data.error || 'Ошибка удаления рецепта')
      }
      setDeleteOpen(false)
      window.dispatchEvent(new CustomEvent('recipe:deleted', { detail: { id: recipe.id } }))
    } catch (e) {
      alert(e instanceof Error ? e.message : 'Ошибка удаления рецепта')
    } finally {
      setDeleting(false)
    }
  }

  const handleFlip = (e: React.MouseEvent) => {
    e.preventDefault()
    e.stopPropagation()
    setIsFlipped(!isFlipped)
  }

  return (
    <div 
      className="recipe-card-3d"
      style={{ 
        perspective: '1000px',
        width: '100%',
        height: `${height}px`
      }}
      onMouseEnter={() => setHovered(true)}
      onMouseLeave={() => { setHovered(false); setIsFlipped(false) }}
    >
      <div 
        className={`card-inner ${isFlipped ? 'flipped' : ''}`}
        style={{
          position: 'relative',
          width: '100%',
          height: '100%',
          textAlign: 'left',
          transition: 'transform 0.6s',
          transformStyle: 'preserve-3d',
          cursor: 'pointer'
        }}
      >
        {/* Front side */}
        <div 
          className="card-front"
          style={{
            position: 'absolute',
            width: '100%',
            height: '100%',
            backfaceVisibility: 'hidden',
            borderRadius: '12px',
            border: '1px solid #e5e7eb',
            overflow: 'hidden',
            background: 'white',
            boxShadow: hovered ? '0 4px 12px rgba(0, 0, 0, 0.15)' : '0 2px 4px rgba(0, 0, 0, 0.1)'
          }}
        >
          <Link 
            to={'/recipe/' + recipe.id} 
            style={{ 
              display: 'flex', 
              flexDirection: 'column',
              width: '100%',
              height: '100%',
              color: 'inherit',
              textDecoration: 'none'
            }} 
            onClick={(e) => e.stopPropagation()}
          >
            <div style={{ position: 'relative', height: '200px', background: '#f8f9fa', flexShrink: 0 }}>
              <img 
                src={imgs[imgIndex]} 
                alt="" 
                style={{ 
                  position: 'absolute', 
                  top: 0, 
                  left: 0, 
                  width: '100%', 
                  height: '100%', 
                  objectFit: 'cover' 
                }} 
              />
              {imgs.length > 1 && (
                <>
                  <button 
                    type="button" 
                    onClick={(e) => { e.preventDefault(); e.stopPropagation(); setImgIndex(i => (i - 1 + imgs.length) % imgs.length) }} 
                    style={{ 
                      position: 'absolute', 
                      left: 4, 
                      top: '50%', 
                      transform: 'translateY(-50%)', 
                      width: 32, 
                      height: 32, 
                      borderRadius: '50%', 
                      background: 'rgba(255,255,255,0.8)',
                      border: 'none',
                      cursor: 'pointer'
                    }}
                  >
                    ‹
                  </button>
                  <button 
                    type="button" 
                    onClick={(e) => { e.preventDefault(); e.stopPropagation(); setImgIndex(i => (i + 1) % imgs.length) }} 
                    style={{ 
                      position: 'absolute', 
                      right: 4, 
                      top: '50%', 
                      transform: 'translateY(-50%)', 
                      width: 32, 
                      height: 32, 
                      borderRadius: '50%', 
                      background: 'rgba(255,255,255,0.8)',
                      border: 'none',
                      cursor: 'pointer'
                    }}
                  >
                    ›
                  </button>
                </>
              )}
              {showStatus && (
                <span style={{ 
                  position: 'absolute', 
                  bottom: 8, 
                  right: 8, 
                  background: statusColor, 
                  color: 'white', 
                  padding: '4px 8px', 
                  borderRadius: '6px', 
                  fontSize: '0.8em' 
                }}>
                  {statusText}
                </span>
              )}
              {canDelete && (
                <button
                  type="button"
                  onClick={(e) => { e.preventDefault(); e.stopPropagation(); setDeleteOpen(true) }}
                  aria-label="Удалить рецепт"
                  title="Удалить рецепт"
                  style={{
                    position: 'absolute',
                    top: 8,
                    right: 8,
                    width: 32,
                    height: 32,
                    borderRadius: '50%',
                    background: 'rgba(239, 68, 68, 0.15)',
                    border: '1px solid rgba(239, 68, 68, 0.35)',
                    color: '#ef4444',
                    fontWeight: 700,
                    fontSize: 18,
                    lineHeight: '28px',
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'center',
                    opacity: hovered ? 1 : 0,
                    pointerEvents: hovered ? 'auto' : 'none'
                  }}
                >
                  ×
                </button>
              )}
              {deleteOpen && (
                <div
                  onClick={(e) => { e.preventDefault(); e.stopPropagation(); setDeleteOpen(false) }}
                  style={{
                    position: 'absolute',
                    inset: 0,
                    background: 'rgba(0,0,0,0.45)',
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'center',
                    padding: 16
                  }}
                >
                  <div
                    onClick={(e) => { e.preventDefault(); e.stopPropagation() }}
                    style={{
                      width: '100%',
                      maxWidth: 360,
                      background: 'white',
                      borderRadius: 12,
                      border: '1px solid var(--border)',
                      padding: 16
                    }}
                  >
                    <div style={{ fontWeight: 700, marginBottom: 8 }}>Подтвердите удаление</div>
                    <div style={{ color: 'var(--text-muted)', fontSize: 14, marginBottom: 14 }}>
                      Рецепт будет удалён без возможности восстановления.
                    </div>
                    <div style={{ display: 'flex', gap: 10 }}>
                      <button
                        type="button"
                        className="btn-outline"
                        style={{ flex: 1 }}
                        disabled={deleting}
                        onClick={() => setDeleteOpen(false)}
                      >
                        Оставить
                      </button>
                      <button
                        type="button"
                        disabled={deleting}
                        onClick={confirmDelete}
                        style={{
                          flex: 1,
                          padding: '10px 20px',
                          borderRadius: 'var(--radius-sm)',
                          fontWeight: 600,
                          background: 'rgba(239, 68, 68, 0.15)',
                          color: '#ef4444',
                          border: '1px solid rgba(239, 68, 68, 0.35)'
                        }}
                      >
                        {deleting ? 'Удаление...' : 'Удалить'}
                      </button>
                    </div>
                  </div>
                </div>
              )}
            </div>
            <div style={{ padding: '16px', flex: 1, display: 'flex', flexDirection: 'column' }}>
              <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginBottom: 8 }}>
                <Link 
                  to={'/profile/' + recipe.author.userName} 
                  onClick={e => e.stopPropagation()} 
                  style={{ fontWeight: 600, color: '#6366f1', textDecoration: 'none', display: 'flex', alignItems: 'center', gap: 8 }}
                >
                  <img
                    src={recipe.author.avatarUrl || '/icons/default-avatar.svg'}
                    alt=""
                    style={{ width: 22, height: 22, borderRadius: '50%', objectFit: 'cover', border: '1px solid var(--border)' }}
                  />
                  <span>{recipe.author.displayName ? recipe.author.displayName : '@' + recipe.author.userName}</span>
                </Link>
                {canSubscribe && (
                  <span
                    onClick={subscribe}
                    onMouseEnter={(e) => (e.currentTarget.style.color = 'var(--gradient-start)')}
                    onMouseLeave={(e) => (e.currentTarget.style.color = '#9ca3af')}
                    style={{ fontSize: '0.85em', color: '#9ca3af', cursor: 'pointer', userSelect: 'none' }}
                  >
                    {subscribed ? 'Вы подписаны' : 'Подписаться'}
                  </span>
                )}
              </div>
              <h3 style={{ fontSize: '1.1em', marginBottom: 8 }}>{recipe.title}</h3>
              <div style={{ display: 'flex', gap: 12, marginBottom: 8, flexWrap: 'wrap' }}>
                <button 
                  type="button" 
                  onClick={handleFlip}
                  className="btn-outline" 
                  style={{ fontSize: '0.85em' }}
                >
                  Ингредиенты x{recipe.ingredientsCount}
                </button>
                <span style={{ display: 'flex', alignItems: 'center', gap: 4, color: '#9ca3af', fontSize: '0.9em' }}>
                  <img src="/icons/clock.svg" alt="" width={16} /> {recipe.cookingTimeMinutes} мин
                </span>
              </div>
              <p 
                style={{ fontSize: '0.9em', color: '#9ca3af', marginBottom: 12, flex: 1 }} 
                title={recipe.description}
              >
                {recipe.description.slice(0, 100)}{recipe.description.length > 100 ? '…' : ''}
              </p>
              <div style={{ display: 'flex', alignItems: 'center', gap: 16, marginTop: 'auto' }}>
                <button 
                  type="button" 
                  onClick={like} 
                  style={{ 
                    display: 'flex', 
                    alignItems: 'center', 
                    gap: 4, 
                    background: 'none', 
                    border: 'none', 
                    cursor: 'pointer',
                    fontSize: '0.9em'
                  }}
                >
                  <img 
                    src={liked ? '/icons/like-filled.svg' : '/icons/like.svg'} 
                    alt="" 
                    width={20} 
                  /> 
                  {likesCount}
                </button>
                <span style={{ display: 'flex', alignItems: 'center', gap: 6, fontSize: '0.9em' }}>
                  <img src="/icons/comment.svg" alt="" width={18} />
                  {recipe.commentsCount}
                </span>
                <span style={{ display: 'flex', alignItems: 'center', gap: 4, color: '#9ca3af', fontSize: '0.9em' }}>
                  <img src="/icons/eye.svg" alt="" width={18} /> {recipe.viewsCount}
                </span>
                <button 
                  type="button" 
                  onClick={toggleFav}
                  style={{ 
                    background: 'none', 
                    border: 'none', 
                    cursor: 'pointer' 
                  }}
                >
                  <img 
                    src={fav ? '/icons/fav-filled.svg' : '/icons/fav.svg'} 
                    alt="" 
                    width={20} 
                  />
                </button>
              </div>
            </div>
          </Link>
        </div>

        {/* Back side */}
        <div 
          className="card-back"
          style={{
            position: 'absolute',
            width: '100%',
            height: '100%',
            backfaceVisibility: 'hidden',
            borderRadius: '12px',
            border: '1px solid #e5e7eb',
            background: 'white',
            boxShadow: hovered ? '0 4px 12px rgba(0, 0, 0, 0.15)' : '0 2px 4px rgba(0, 0, 0, 0.1)',
            transform: 'rotateY(180deg)',
            display: 'flex',
            flexDirection: 'column',
            padding: '20px',
            overflow: 'hidden'
          }}
        >
          <div style={{ marginBottom: '0px', flexShrink: 0 }}>
            <h3 style={{ fontSize: '1.2em', fontWeight: 600, color: '#333', marginBottom: '12px' }}>
              Ингредиенты
            </h3>
          </div>
          <div style={{ flex: 1, overflowY: 'auto', paddingRight: '8px' }}>
            <div style={{ display: 'flex', flexDirection: 'column', gap: '10px' }}>
              {(recipe.ingredients || []).map((ing, index) => (
                <div 
                  key={ing.productId} 
                  style={{ 
                    display: 'flex', 
                    alignItems: 'center', 
                    gap: '12px', 
                    padding: '8px', 
                    background: '#f8f9fa', 
                    borderRadius: '8px',
                    border: '1px solid #e5e7eb'
                  }}
                >
                  {ing.productIconUrl && (
                    <img 
                      src={ing.productIconUrl} 
                      alt={ing.productName} 
                      width={24} 
                      height={24} 
                      style={{ borderRadius: '4px' }}
                    />
                  )}
                  <div style={{ flex: 1, minWidth: 0 }}>
                    <div style={{ fontWeight: 500, color: '#333', marginBottom: '2px' }}>
                      {ing.productName}
                    </div>
                    <div style={{ color: '#666', fontSize: '0.9em' }}>
                      {ing.amount} {ing.productUnit}
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </div>
          <div style={{ marginTop: '20px', flexShrink: 0 }}>
            <button 
              onClick={handleFlip}
              className="btn-primary"
              style={{ width: '100%' }}
            >
              ← Вернуться к рецепту
            </button>
          </div>
        </div>
      </div>
    </div>
  )
}
