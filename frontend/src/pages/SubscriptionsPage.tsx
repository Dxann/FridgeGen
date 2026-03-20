import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { apiGet } from '../api/client'
import { RecipeGrid } from '../components/RecipeGrid'

type Subscription = {
  id: string
  userName: string
  displayName?: string | null
  avatarUrl?: string | null
  followersCount: number
}

// Используем тот же тип Recipe, что и в RecipeGrid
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

export function SubscriptionsPage() {
  const [subscriptions, setSubscriptions] = useState<Subscription[]>([])
  const [recipes, setRecipes] = useState<Recipe[]>([])
  const [loading, setLoading] = useState(true)
  const [hasMore, setHasMore] = useState(false)

  useEffect(() => {
    const loadData = async () => {
      try {
        const [followingRes, feedRes] = await Promise.all([
          apiGet<Subscription[]>('/subscriptions/following'),
          apiGet<{ recipes: Recipe[], hasMore: boolean }>('/subscriptions/feed')
        ])
        setSubscriptions(followingRes)
        setRecipes(feedRes.recipes)
        setHasMore(feedRes.hasMore)
      } catch (error) {
        console.error('Failed to load subscriptions:', error)
      } finally {
        setLoading(false)
      }
    }

    loadData()
  }, [])

  if (loading) {
    return (
      <div style={{ maxWidth: 1200, margin: '0 auto', padding: 24 }}>
        <h1 className="gradient-text">Подписки</h1>
        <div>Загрузка...</div>
      </div>
    )
  }

  return (
    <div style={{ maxWidth: 1200, margin: '0 auto', padding: 24 }}>
      <h1 className="gradient-text" style={{ marginBottom: 24 }}>Подписки</h1>
      
      <div style={{ display: 'flex', gap: 32 }}>
        {/* Левая колонка - список подписок */}
        <div style={{ flex: '0 0 280px' }}>
          <h2 style={{ fontSize: '1.2em', marginBottom: 16, color: 'var(--text)' }}>Мои подписки</h2>
          {subscriptions.length === 0 ? (
            <p style={{ color: 'var(--text-muted)' }}>У вас пока нет подписок</p>
          ) : (
            <div style={{ display: 'flex', flexDirection: 'column', gap: 8 }}>
              {subscriptions.map(sub => (
                <Link
                  key={sub.id}
                  to={`/profile/${sub.userName}`}
                  style={{
                    display: 'flex',
                    alignItems: 'center',
                    gap: 12,
                    padding: 12,
                    borderRadius: 8,
                    border: '1px solid var(--border)',
                    textDecoration: 'none',
                    color: 'var(--text)',
                    transition: 'all 0.2s ease'
                  }}
                  onMouseEnter={(e) => {
                    e.currentTarget.style.backgroundColor = 'var(--bg-hover)'
                    e.currentTarget.style.borderColor = 'var(--gradient-start)'
                  }}
                  onMouseLeave={(e) => {
                    e.currentTarget.style.backgroundColor = 'transparent'
                    e.currentTarget.style.borderColor = 'var(--border)'
                  }}
                >
                  <img
                    src={sub.avatarUrl || '/icons/default-avatar.svg'}
                    alt=""
                    style={{ width: 40, height: 40, borderRadius: '50%', objectFit: 'cover' }}
                  />
                  <div style={{ flex: 1, minWidth: 0 }}>
                    <div style={{ fontWeight: 600, fontSize: '0.9em', whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>
                      {sub.displayName || sub.userName}
                    </div>
                    <div style={{ fontSize: '0.8em', color: 'var(--text-muted)' }}>
                      @{sub.userName} · {sub.followersCount} подписчиков
                    </div>
                  </div>
                </Link>
              ))}
            </div>
          )}
        </div>

        {/* Правая колонка - лента рецептов */}
        <div style={{ flex: 1 }}>
          <h2 style={{ fontSize: '1.2em', marginBottom: 16, color: 'var(--text)' }}>
            Рецепты от подписок
            {recipes.length > 0 && (
              <span style={{ fontSize: '0.9em', color: 'var(--text-muted)', fontWeight: 400, marginLeft: 8 }}>
                ({recipes.length})
              </span>
            )}
          </h2>
          {recipes.length === 0 ? (
            <div style={{ textAlign: 'center', padding: '48px 0', color: 'var(--text-muted)' }}>
              <p style={{ fontSize: '1.1em', marginBottom: 8 }}>Нет рецептов от подписок</p>
              <p>Подпишитесь на авторов, чтобы видеть их рецепты здесь</p>
            </div>
          ) : (
            <RecipeGrid recipes={recipes} loading={false} hasMore={hasMore} cardHeight={525} />
          )}
        </div>
      </div>
    </div>
  )
}
