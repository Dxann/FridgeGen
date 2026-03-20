import { useParams, Link } from 'react-router-dom'
import { useState, useEffect, useRef } from 'react'
import { apiGet, apiPost } from '../api/client'
import { useAuth } from '../hooks/useAuth'

type CommentUserDto = {
  id: string
  userName: string
  displayName?: string | null
  avatarUrl?: string | null
}

type RecipeCommentDto = {
  id: string
  text: string
  createdAt: string
  userId: string
  user: CommentUserDto
  repliesCount: number
  likesCount: number
  isLikedByCurrentUser: boolean
  replies: Array<{
    id: string
    text: string
    createdAt: string
    userId: string
    parentCommentId: string
    user: CommentUserDto
  }>
}

type RecipeDetail = {
  id: string
  title: string
  description: string
  fullDescription: string
  descriptionType: string
  textDescription?: string | null
  steps: { orderIndex: number; description: string; imageUrl?: string | null }[]
  cookingTimeMinutes: number
  caloriesPerServing?: number
  servingsCount: number
  status: number
  likesCount: number
  viewsCount: number
  isLikedByCurrentUser: boolean
  isInFavorites: boolean
  imageUrls: string[]
  author: { id: string; userName: string; displayName?: string | null; avatarUrl?: string }
  isSubscribedToAuthor: boolean
  ingredientsCount: number
  ingredients: { productName: string; productIconUrl?: string; amount: string; productUnit: string }[]
  categoryName: string
}

export function RecipePage() {
  const { id } = useParams<{ id: string }>()
  const { token, userId } = useAuth()
  const [recipe, setRecipe] = useState<RecipeDetail | null>(null)
  const [ingredientsOpen, setIngredientsOpen] = useState(false)
  const [lightboxUrl, setLightboxUrl] = useState<string | null>(null)
  const [mainImgIndex, setMainImgIndex] = useState(0)
  const [hoveredStep, setHoveredStep] = useState<number | null>(null)

  const [comments, setComments] = useState<RecipeCommentDto[]>([])
  const [commentsTotal, setCommentsTotal] = useState(0)
  const [commentsSort, setCommentsSort] = useState<'popular' | 'new' | 'old'>('popular')
  const [commentsSortOpen, setCommentsSortOpen] = useState(false)
  const [commentText, setCommentText] = useState('')
  const [commentError, setCommentError] = useState<string | null>(null)
  const [replyOpenFor, setReplyOpenFor] = useState<string | null>(null)
  const [replyText, setReplyText] = useState('')
  const [expandedReplies, setExpandedReplies] = useState<Record<string, boolean>>({})

  const [emojiOpen, setEmojiOpen] = useState<'comment' | 'reply' | null>(null)
  const commentRef = useRef<HTMLTextAreaElement | null>(null)
  const replyRef = useRef<HTMLTextAreaElement | null>(null)

  const EMOJIS = ['😀','😁','😂','🤣','😊','😍','😘','😎','🤔','😅','😭','😡','👍','👎','🙏','🔥','❤️','💔','🎉','✅','⭐','🍳','🥗','🍕','🍰']

  const insertEmoji = (target: 'comment' | 'reply', emoji: string) => {
    const el = target === 'comment' ? commentRef.current : replyRef.current
    if (!el) {
      if (target === 'comment') setCommentText(t => t + emoji)
      else setReplyText(t => t + emoji)
      setEmojiOpen(null)
      return
    }

    const start = el.selectionStart ?? 0
    const end = el.selectionEnd ?? 0
    const nextValue = (target === 'comment' ? commentText : replyText).slice(0, start) + emoji + (target === 'comment' ? commentText : replyText).slice(end)
    if (target === 'comment') setCommentText(nextValue)
    else setReplyText(nextValue)

    requestAnimationFrame(() => {
      el.focus()
      const pos = start + emoji.length
      el.setSelectionRange(pos, pos)
    })
    setEmojiOpen(null)
  }

  useEffect(() => {
    if (!id) return
    apiGet<RecipeDetail>('/recipes/' + id).then(setRecipe).catch(() => setRecipe(null))
  }, [id])

  const fetchComments = async (recipeId: string, sort: 'popular' | 'new' | 'old') => {
    const data = await apiGet<{ comments?: RecipeCommentDto[]; totalCount?: number }>(`/recipes/${recipeId}/comments?sort=${sort}`)
    setComments(Array.isArray(data.comments) ? data.comments : [])
    setCommentsTotal(typeof data.totalCount === 'number' ? data.totalCount : 0)
  }

  const toggleCommentLike = async (commentId: string) => {
    if (!id || !token) return
    try {
      const data = await apiPost<{ likesCount: number; isLikedByCurrentUser: boolean }>(`/recipes/${id}/comments/${commentId}/like`, {})
      setComments(prev => prev.map(c => (c.id === commentId ? { ...c, likesCount: data.likesCount, isLikedByCurrentUser: data.isLikedByCurrentUser } : c)))
    } catch {
    }
  }

  useEffect(() => {
    if (!id) return
    fetchComments(id, commentsSort).catch(() => {
      setComments([])
      setCommentsTotal(0)
    })
  }, [id, commentsSort])

  useEffect(() => {
    setMainImgIndex(0)
  }, [recipe?.id])

  useEffect(() => {
    const onKey = (e: KeyboardEvent) => {
      if (e.key === 'Escape') setLightboxUrl(null)
    }
    if (lightboxUrl) window.addEventListener('keydown', onKey)
    return () => window.removeEventListener('keydown', onKey)
  }, [lightboxUrl])

  const like = () => {
    if (!id || !token) return
    apiPost('/recipes/' + id + '/like', {}).then(() => setRecipe(r => r ? { ...r, isLikedByCurrentUser: !r.isLikedByCurrentUser, likesCount: r.likesCount + (r.isLikedByCurrentUser ? -1 : 1) } : null)).catch(() => {})
  }

  const subscribe = () => {
    if (!id || !token || !recipe) return
    if (recipe.author.id === userId) return
    fetch(`/api/recipes/${id}/subscribe?authorId=${recipe.author.id}`, {
      method: 'POST',
      headers: { Authorization: 'Bearer ' + token }
    }).then(() => {
      setRecipe(r => (r ? { ...r, isSubscribedToAuthor: !r.isSubscribedToAuthor } : r))
    }).catch(() => {})
  }
  const favorite = () => {
    if (!id || !token) return
    apiPost('/recipes/' + id + '/favorite', {}).then(() => setRecipe(r => r ? { ...r, isInFavorites: !r.isInFavorites } : null)).catch(() => {})
  }

  const formatCommentDate = (iso: string) => {
    const d = new Date(iso)
    const now = new Date()
    const sameDay = d.getFullYear() === now.getFullYear() && d.getMonth() === now.getMonth() && d.getDate() === now.getDate()
    if (sameDay) {
      const hh = String(d.getHours()).padStart(2, '0')
      const mm = String(d.getMinutes()).padStart(2, '0')
      return `Сегодня ${hh}:${mm}`
    }
    return d.toLocaleDateString() + ' ' + d.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
  }

  const postComment = async () => {
    if (!id || !token) return
    setCommentError(null)
    try {
      await apiPost(`/recipes/${id}/comments`, { text: commentText, parentCommentId: null })
      setCommentText('')
      await fetchComments(id, commentsSort)
    } catch (e) {
      setCommentError(e instanceof Error ? e.message : 'Не удалось отправить комментарий')
    }
  }

  const postReply = async (parentId: string) => {
    if (!id || !token) return
    setCommentError(null)
    try {
      await apiPost(`/recipes/${id}/comments`, { text: replyText, parentCommentId: parentId })
      setReplyText('')
      setReplyOpenFor(null)
      setExpandedReplies(prev => ({ ...prev, [parentId]: true }))
      await fetchComments(id, commentsSort)
    } catch (e) {
      setCommentError(e instanceof Error ? e.message : 'Не удалось отправить ответ')
    }
  }

  if (!recipe) return <div style={{ padding: 48, textAlign: 'center' }}>Загрузка...</div>

  const mainImgs = recipe.imageUrls && recipe.imageUrls.length > 0 ? recipe.imageUrls : ['/icons/placeholder-recipe.svg']
  const top = mainImgs[mainImgIndex % mainImgs.length]
  const second = mainImgs[(mainImgIndex + 1) % mainImgs.length]
  const third = mainImgs[(mainImgIndex + 2) % mainImgs.length]

  return (
    <div style={{ maxWidth: 720, margin: '0 auto', padding: 24 }}>
      <div style={{ marginBottom: 24, display: 'flex', alignItems: 'center', gap: 12, flexWrap: 'wrap' }}>
        <Link
          to={'/profile/' + recipe.author.userName}
          style={{ color: 'var(--gradient-start)', fontWeight: 600, display: 'inline-flex', alignItems: 'center', gap: 10 }}
        >
          <img
            src={recipe.author.avatarUrl || '/icons/default-avatar.svg'}
            alt=""
            style={{ width: 26, height: 26, borderRadius: '50%', objectFit: 'cover', border: '1px solid var(--border)' }}
          />
          <span>{recipe.author.displayName ? recipe.author.displayName : '@' + recipe.author.userName}</span>
        </Link>
        {token && recipe.author.id !== userId && (
          <button
            className="btn-outline"
            onClick={subscribe}
            onMouseEnter={(e) => (e.currentTarget.style.color = 'var(--gradient-start)')}
            onMouseLeave={(e) => (e.currentTarget.style.color = '')}
          >
            {recipe.isSubscribedToAuthor ? 'Вы подписаны' : 'Подписаться'}
          </button>
        )}
      </div>

      <div style={{ marginBottom: 18 }}>
        <button
          type="button"
          onClick={() => setMainImgIndex(i => (i + 1) % mainImgs.length)}
          style={{
            width: '100%',
            maxWidth: 620,
            display: 'block',
            margin: '0 auto',
            background: 'transparent',
            border: 'none',
            padding: 0,
            cursor: mainImgs.length > 1 ? 'pointer' : 'default'
          }}
          aria-label="Перелистать фото"
        >
          <div style={{ position: 'relative', height: 330 }}>
            {mainImgs.length >= 3 && (
              <img
                src={third}
                alt=""
                style={{
                  position: 'absolute',
                  left: '50%',
                  transform: 'translateX(calc(-50% - 120px)) translateY(16px) rotate(-4deg)',
                  width: '78%',
                  height: 300,
                  objectFit: 'cover',
                  borderRadius: 16,
                  boxShadow: '0 12px 30px rgba(0,0,0,0.18)',
                  border: '1px solid var(--border)'
                }}
              />
            )}
            {mainImgs.length >= 2 && (
              <img
                src={second}
                alt=""
                style={{
                  position: 'absolute',
                  left: '50%',
                  transform: 'translateX(calc(-50% - 60px)) translateY(8px) rotate(-2deg)',
                  width: '86%',
                  height: 310,
                  objectFit: 'cover',
                  borderRadius: 16,
                  boxShadow: '0 14px 34px rgba(0,0,0,0.22)',
                  border: '1px solid var(--border)'
                }}
              />
            )}
            <img
              src={top}
              alt={recipe.title}
              style={{
                position: 'absolute',
                left: '50%',
                transform: 'translateX(-50%) rotate(0deg)',
                width: '94%',
                height: 320,
                objectFit: 'cover',
                borderRadius: 16,
                boxShadow: '0 16px 40px rgba(0,0,0,0.26)',
                border: '1px solid var(--border)'
              }}
            />

            {mainImgs.length > 1 && (
              <div
                style={{
                  position: 'absolute',
                  right: 14,
                  bottom: 12,
                  padding: '6px 10px',
                  borderRadius: 999,
                  background: 'rgba(0,0,0,0.45)',
                  color: '#fff',
                  fontSize: 12,
                  border: '1px solid rgba(255,255,255,0.25)'
                }}
              >
                {mainImgIndex % mainImgs.length + 1}/{mainImgs.length}
              </div>
            )}
          </div>
        </button>
      </div>
      <h1 style={{ marginBottom: 16 }}>{recipe.title}</h1>
      <div style={{ display: 'flex', gap: 16, flexWrap: 'wrap', marginBottom: 24 }}>
        <button onClick={() => setIngredientsOpen(!ingredientsOpen)} className="btn-outline">Ингредиенты x{recipe.ingredientsCount}</button>
        <span style={{ display: 'flex', alignItems: 'center', gap: 6, color: 'var(--text-muted)' }}><img src="/icons/clock.svg" alt="" width={18} /> {recipe.cookingTimeMinutes} мин</span>
      </div>
      {ingredientsOpen && (
        <ul style={{ marginBottom: 24, paddingLeft: 24 }}>
          {recipe.ingredients.map((ing, i) => (
            <li key={i} style={{ display: 'flex', alignItems: 'center', gap: 8, marginBottom: 8 }}>
              {ing.productIconUrl && <img src={ing.productIconUrl} alt="" width={24} height={24} />}
              <span>{ing.productName} — {ing.amount} {ing.productUnit}</span>
            </li>
          ))}
        </ul>
      )}

      {recipe.descriptionType === 'text' ? (
        <p style={{ whiteSpace: 'pre-wrap', marginBottom: 24 }}>{recipe.textDescription || recipe.fullDescription}</p>
      ) : (
        <div style={{ marginBottom: 24 }}>
          {recipe.steps.length > 0 ? (
            <ol style={{ paddingLeft: 20 }}>
              {recipe.steps
                .slice()
                .sort((a, b) => a.orderIndex - b.orderIndex)
                .map((s) => (
                  <li key={s.orderIndex} style={{ marginBottom: 12 }}>
                    <div style={{ whiteSpace: 'pre-wrap' }}>{s.description}</div>
                    {s.imageUrl && (
                      <div style={{ marginTop: 8 }}>
                        <button
                          type="button"
                          onMouseEnter={() => setHoveredStep(s.orderIndex)}
                          onMouseLeave={() => setHoveredStep(prev => (prev === s.orderIndex ? null : prev))}
                          onClick={() => setLightboxUrl(s.imageUrl || null)}
                          style={{
                            maxWidth: 600,
                            width: '100%',
                            border: 'none',
                            background: 'transparent',
                            padding: 0,
                            cursor: 'pointer',
                            display: 'block'
                          }}
                          aria-label="Открыть фото шага"
                        >
                          <div
                            style={{
                              position: 'relative',
                              width: '100%',
                              maxWidth: 600,
                              maxHeight: 500,
                              overflow: 'hidden',
                              borderRadius: 14,
                              border: '1px solid var(--border)',
                              boxShadow: '0 10px 26px rgba(0,0,0,0.16)'
                            }}
                          >
                            <img
                              src={s.imageUrl}
                              alt="step"
                              style={{
                                width: '100%',
                                maxHeight: 500,
                                display: 'block',
                                objectFit: 'cover'
                              }}
                            />
                            <div
                              style={{
                                position: 'absolute',
                                inset: 0,
                                background: 'rgba(0,0,0,0.45)',
                                opacity: hoveredStep === s.orderIndex ? 1 : 0,
                                transition: 'opacity 160ms ease',
                                display: 'flex',
                                alignItems: 'flex-end',
                                justifyContent: 'center',
                                padding: 14
                              }}
                            >
                              <div
                                style={{
                                  color: '#fff',
                                  fontSize: 14,
                                  fontWeight: 600,
                                  textShadow: '0 2px 10px rgba(0,0,0,0.6)'
                                }}
                              >
                                Нажмите чтобы открыть
                              </div>
                            </div>
                          </div>
                        </button>
                      </div>
                    )}
                  </li>
                ))}
            </ol>
          ) : (
            <p style={{ whiteSpace: 'pre-wrap' }}>{recipe.fullDescription}</p>
          )}
        </div>
      )}

      {lightboxUrl && (
        <div
          onClick={() => setLightboxUrl(null)}
          style={{
            position: 'fixed',
            inset: 0,
            background: 'rgba(0,0,0,0.75)',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            padding: 24,
            zIndex: 1000
          }}
        >
          <div
            onClick={(e) => e.stopPropagation()}
            style={{
              position: 'relative',
              width: '100%',
              maxWidth: 960
            }}
          >
            <button
              type="button"
              onClick={() => setLightboxUrl(null)}
              className="btn-outline"
              style={{
                position: 'absolute',
                top: -48,
                right: 0,
                color: '#fff',
                borderColor: 'rgba(255,255,255,0.6)'
              }}
            >
              Закрыть
            </button>
            <img
              key={lightboxUrl}
              src={lightboxUrl}
              alt="step"
              style={{
                maxHeight: '85vh',
                maxWidth: '100%',
                objectFit: 'contain',
                borderRadius: 12,
                border: '1px solid rgba(255,255,255,0.25)',
                background: 'rgba(0,0,0,0.2)'
              }}
            />
          </div>
        </div>
      )}
      <div style={{ display: 'flex', gap: 16, alignItems: 'center' }}>
        <button onClick={like} style={{ display: 'flex', alignItems: 'center', gap: 6 }}>
          <img src={recipe.isLikedByCurrentUser ? '/icons/like-filled.svg' : '/icons/like.svg'} alt="" width={24} />
          {recipe.likesCount}
        </button>
        <span style={{ display: 'flex', alignItems: 'center', gap: 6, color: 'var(--text-muted)' }}><img src="/icons/eye.svg" alt="" width={20} /> {recipe.viewsCount}</span>
        <button onClick={favorite}><img src={recipe.isInFavorites ? '/icons/fav-filled.svg' : '/icons/fav.svg'} alt="" width={24} /></button>
      </div>

      <div style={{ marginTop: 28, borderTop: '1px solid var(--border)', paddingTop: 18 }}>
        <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', gap: 16, marginBottom: 14 }}>
          <div style={{ fontWeight: 800, fontSize: 18 }}>
            Комментарии <span style={{ color: 'var(--text-muted)', fontWeight: 700 }}>({commentsTotal})</span>
          </div>
          <div style={{ position: 'relative' }}>
            <button
              type="button"
              className="btn-outline"
              style={{ padding: '6px 10px', fontWeight: 700 }}
              onClick={() => setCommentsSortOpen(o => !o)}
            >
              {commentsSort === 'popular' ? 'Популярные' : commentsSort === 'new' ? 'Новые' : 'Старые'}
              <span style={{ marginLeft: 8 }}>▾</span>
            </button>

            {commentsSortOpen && (
              <div
                style={{
                  position: 'absolute',
                  right: 0,
                  top: 'calc(100% + 6px)',
                  minWidth: 160,
                  background: 'var(--bg)',
                  border: '1px solid var(--border)',
                  borderRadius: 12,
                  boxShadow: '0 10px 26px rgba(0,0,0,0.14)',
                  overflow: 'hidden',
                  zIndex: 50
                }}
              >
                <button
                  type="button"
                  onClick={() => { setCommentsSort('popular'); setCommentsSortOpen(false) }}
                  style={{ width: '100%', textAlign: 'left', padding: '10px 12px', background: 'transparent', border: 'none', cursor: 'pointer', fontWeight: 700 }}
                >
                  Популярные
                </button>
                <button
                  type="button"
                  onClick={() => { setCommentsSort('new'); setCommentsSortOpen(false) }}
                  style={{ width: '100%', textAlign: 'left', padding: '10px 12px', background: 'transparent', border: 'none', cursor: 'pointer', fontWeight: 700 }}
                >
                  Новые
                </button>
                <button
                  type="button"
                  onClick={() => { setCommentsSort('old'); setCommentsSortOpen(false) }}
                  style={{ width: '100%', textAlign: 'left', padding: '10px 12px', background: 'transparent', border: 'none', cursor: 'pointer', fontWeight: 700 }}
                >
                  Старые
                </button>
              </div>
            )}
          </div>
        </div>

        <div style={{ display: 'flex', gap: 10, alignItems: 'flex-start', marginBottom: 16 }}>
          <img
            src={localStorage.getItem('avatarUrl') || '/icons/default-avatar.svg'}
            alt=""
            style={{ width: 34, height: 34, borderRadius: '50%', objectFit: 'cover', border: '1px solid var(--border)' }}
          />
          <div style={{ flex: 1 }}>
            <div style={{ display: 'flex', gap: 10, alignItems: 'stretch' }}>
              <textarea
                placeholder="написать комментарий"
                value={commentText}
                onChange={(e) => setCommentText(e.target.value)}
                ref={commentRef}
                style={{
                  flex: 1,
                  minHeight: 70,
                  resize: 'vertical',
                  padding: '10px 12px',
                  borderRadius: 12,
                  border: '1px solid var(--border)',
                  outline: 'none'
                }}
                disabled={!token}
              />

              <div style={{ display: 'flex', flexDirection: 'column', gap: 8, justifyContent: 'flex-end' }}>
                {token && (
                  <div style={{ position: 'relative' }}>
                    <button
                      type="button"
                      className="btn-outline"
                      onClick={() => setEmojiOpen(prev => (prev === 'comment' ? null : 'comment'))}
                      title="Эмодзи"
                      style={{ width: 120 }}
                    >
                      🙂
                    </button>
                    {emojiOpen === 'comment' && (
                      <div
                        style={{
                          position: 'absolute',
                          right: 0,
                          top: 'calc(100% + 8px)',
                          background: 'white',
                          border: '1px solid var(--border)',
                          borderRadius: 12,
                          padding: 10,
                          boxShadow: '0 10px 24px rgba(0,0,0,0.12)',
                          display: 'grid',
                          gridTemplateColumns: 'repeat(8, 1fr)',
                          gap: 6,
                          zIndex: 20,
                          width: 320
                        }}
                      >
                        {EMOJIS.map(e => (
                          <button
                            key={e}
                            type="button"
                            onClick={() => insertEmoji('comment', e)}
                            style={{
                              border: '1px solid var(--border)',
                              background: 'white',
                              borderRadius: 10,
                              padding: '6px 0',
                              cursor: 'pointer'
                            }}
                          >
                            {e}
                          </button>
                        ))}
                      </div>
                    )}
                  </div>
                )}

                {!token ? (
                  <Link
                    to={`/login?redirect=${encodeURIComponent('/recipes/' + id)}`}
                    className="btn-primary"
                    style={{ width: 120, textAlign: 'center' }}
                  >
                    Войти
                  </Link>
                ) : (
                  <button className="btn-primary" onClick={postComment} disabled={!commentText.trim()} style={{ width: 120 }}>
                    Отправить
                  </button>
                )}
              </div>
            </div>

            {commentError && (
              <div style={{ color: '#b00020', fontWeight: 600, marginTop: 8 }}>
                {commentError}
              </div>
            )}
          </div>
        </div>

        <div style={{ display: 'flex', flexDirection: 'column', gap: 14 }}>
          {comments.map((c) => {
            const replies = Array.isArray(c.replies) ? c.replies : []
            const isExpanded = !!expandedReplies[c.id]
            const visibleReplies = isExpanded ? replies : []

            return (
              <div key={c.id} style={{ border: '1px solid var(--border)', borderRadius: 14, padding: 12 }}>
                <div style={{ display: 'flex', gap: 10 }}>
                  <img
                    src={c.user.avatarUrl || '/icons/default-avatar.svg'}
                    alt=""
                    style={{ width: 32, height: 32, borderRadius: '50%', objectFit: 'cover', border: '1px solid var(--border)' }}
                  />
                  <div style={{ flex: 1, minWidth: 0 }}>
                    <div style={{ display: 'flex', alignItems: 'baseline', gap: 10 }}>
                      <div style={{ fontWeight: 800 }}>
                        {c.user.displayName ? c.user.displayName : '@' + c.user.userName}
                      </div>
                      <div style={{ fontSize: 12, color: 'var(--text-muted)' }}>{formatCommentDate(c.createdAt)}</div>
                    </div>
                    <div style={{ whiteSpace: 'pre-wrap', marginTop: 6 }}>{c.text}</div>
                    <div style={{ display: 'flex', alignItems: 'center', gap: 14, marginTop: 10 }}>
                      <button
                        type="button"
                        onClick={() => toggleCommentLike(c.id)}
                        disabled={!token}
                        style={{
                          display: 'inline-flex',
                          alignItems: 'center',
                          gap: 6,
                          border: 'none',
                          background: 'transparent',
                          padding: 0,
                          cursor: token ? 'pointer' : 'default',
                          color: c.isLikedByCurrentUser ? 'var(--gradient-start)' : 'var(--text-muted)',
                          fontWeight: 800
                        }}
                        title={!token ? 'Войдите чтобы поставить лайк' : 'Лайк'}
                      >
                        <img
                          src={c.isLikedByCurrentUser ? '/icons/like-filled.svg' : '/icons/like.svg'}
                          alt=""
                          width={18}
                          height={18}
                        />
                        {c.likesCount}
                      </button>
                      <button
                        type="button"
                        onClick={() => {
                          setReplyOpenFor(prev => (prev === c.id ? null : c.id))
                          setReplyText('')
                        }}
                        style={{
                          border: 'none',
                          background: 'transparent',
                          padding: 0,
                          color: 'var(--gradient-start)',
                          fontWeight: 700,
                          cursor: 'pointer',
                          fontSize: '0.9em'
                        }}
                      >
                        Ответить
                      </button>
                    </div>

                    {replyOpenFor === c.id && (
                      <div style={{ marginTop: 10, display: 'flex', gap: 10, alignItems: 'flex-start' }}>
                        <img
                          src={localStorage.getItem('avatarUrl') || '/icons/default-avatar.svg'}
                          alt=""
                          style={{ width: 28, height: 28, borderRadius: '50%', objectFit: 'cover', border: '1px solid var(--border)' }}
                        />
                        <div style={{ flex: 1 }}>
                          <div style={{ display: 'flex', gap: 10, alignItems: 'stretch' }}>
                            <textarea
                              placeholder="написать комментарий"
                              value={replyText}
                              onChange={(e) => setReplyText(e.target.value)}
                              ref={replyRef}
                              style={{
                                flex: 1,
                                minHeight: 56,
                                resize: 'vertical',
                                padding: '10px 12px',
                                borderRadius: 12,
                                border: '1px solid var(--border)',
                                outline: 'none'
                              }}
                              disabled={!token}
                            />
                            <div style={{ display: 'flex', flexDirection: 'column', gap: 8, justifyContent: 'flex-end' }}>
                              {token && (
                                <div style={{ position: 'relative' }}>
                                  <button
                                    type="button"
                                    className="btn-outline"
                                    onClick={() => setEmojiOpen(prev => (prev === 'reply' ? null : 'reply'))}
                                    title="Эмодзи"
                                    style={{ width: 120 }}
                                  >
                                    🙂
                                  </button>
                                  {emojiOpen === 'reply' && (
                                    <div
                                      style={{
                                        position: 'absolute',
                                        right: 0,
                                        top: 'calc(100% + 8px)',
                                        background: 'white',
                                        border: '1px solid var(--border)',
                                        borderRadius: 12,
                                        padding: 10,
                                        boxShadow: '0 10px 24px rgba(0,0,0,0.12)',
                                        display: 'grid',
                                        gridTemplateColumns: 'repeat(8, 1fr)',
                                        gap: 6,
                                        zIndex: 20,
                                        width: 320
                                      }}
                                    >
                                      {EMOJIS.map(e => (
                                        <button
                                          key={e}
                                          type="button"
                                          onClick={() => insertEmoji('reply', e)}
                                          style={{
                                            border: '1px solid var(--border)',
                                            background: 'white',
                                            borderRadius: 10,
                                            padding: '6px 0',
                                            cursor: 'pointer'
                                          }}
                                        >
                                          {e}
                                        </button>
                                      ))}
                                    </div>
                                  )}
                                </div>
                              )}
                              <button
                                className="btn-primary"
                                onClick={() => postReply(c.id)}
                                disabled={!token || !replyText.trim()}
                                style={{ width: 120 }}
                              >
                                Отправить
                              </button>
                            </div>
                          </div>
                        </div>
                      </div>
                    )}

                    {replies.length > 0 && (
                      <div style={{ marginTop: 12, display: 'flex', flexDirection: 'column', gap: 10 }}>
                        {visibleReplies.map((r) => (
                          <div key={r.id} style={{ display: 'flex', gap: 10, paddingLeft: 18 }}>
                            <img
                              src={r.user.avatarUrl || '/icons/default-avatar.svg'}
                              alt=""
                              style={{ width: 26, height: 26, borderRadius: '50%', objectFit: 'cover', border: '1px solid var(--border)' }}
                            />
                            <div style={{ flex: 1, minWidth: 0 }}>
                              <div style={{ display: 'flex', alignItems: 'baseline', gap: 10 }}>
                                <div style={{ fontWeight: 800 }}>
                                  {r.user.displayName ? r.user.displayName : '@' + r.user.userName}
                                </div>
                                <div style={{ fontSize: 12, color: 'var(--text-muted)' }}>{formatCommentDate(r.createdAt)}</div>
                              </div>
                              <div style={{ whiteSpace: 'pre-wrap', marginTop: 4 }}>{r.text}</div>
                            </div>
                          </div>
                        ))}

                        {!isExpanded && (
                          <div
                            onClick={() => setExpandedReplies(prev => ({ ...prev, [c.id]: true }))}
                            style={{
                              position: 'relative',
                              height: 16,
                              borderRadius: 8,
                              background: 'white',
                              border: '1px solid var(--border)',
                              display: 'flex',
                              alignItems: 'center',
                              justifyContent: 'center',
                              cursor: 'pointer',
                              paddingLeft: 18
                            }}
                          >
                            <span style={{ color: 'black', fontWeight: 400, fontSize: '0.85em' }}>
                              {replies.length} {replies.length === 1 ? 'ответ' : replies.length >= 2 && replies.length <= 4 ? 'ответа' : 'ответов'}
                            </span>
                          </div>
                        )}
                      </div>
                    )}
                  </div>
                </div>
              </div>
            )
          })}
        </div>
      </div>
    </div>
  )
}
